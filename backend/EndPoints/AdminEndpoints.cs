using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.EndPoints;

public static class AdminEndPoints
{
    public static void MapAdminEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/admin")
            .RequireAuthorization(policy =>
                policy.RequireRole("Admin"));

        // GET: Dashboard statistics
        group.MapGet("/dashboard", async (
            TaskStoreContext db,
            UserManager<ApplicationUser> userManager) =>
        {
            return Results.Ok(new
            {
                totalUsers = await userManager.Users.CountAsync(),
                totalTasks = await db.TaskItems.CountAsync(),
                totalCategories = await db.Categories.CountAsync(),
                totalAdmins = (await userManager.GetUsersInRoleAsync("Admin")).Count
            });
        });

        // GET: All users
        group.MapGet("/users", async (
            UserManager<ApplicationUser> userManager,
            TaskStoreContext db) =>
        {
            var users = await userManager.Users
                .OrderBy(u => u.FullName)
                .ToListAsync();

            var admins = await userManager.GetUsersInRoleAsync("Admin");
            var adminIds = admins.Select(u => u.Id).ToHashSet();

            var taskCounts = await db.TaskItems
                .GroupBy(t => t.UserId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.UserId, x => x.Count);

            var result = users.Select(user =>
            {
                var role = adminIds.Contains(user.Id) ? "Admin" : "User";

                return new
                {
                    id = user.Id,
                    fullName = user.FullName,
                    email = user.Email,
                    role,
                    roles = new[] { role },
                    taskCount = taskCounts.GetValueOrDefault(user.Id, 0),
                    emailConfirmed = user.EmailConfirmed
                };
            });

            return Results.Ok(result);
        });

        // POST: Create user
        group.MapPost("/users", async (
            AdminCreateUserRequest request,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager) =>
        {
            if (string.IsNullOrWhiteSpace(request.FullName) ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
                return Results.BadRequest("All fields are required.");

            var role = request.Role.Trim();

            if (role != "User" && role != "Admin")
                return Results.BadRequest("Invalid role.");

            var email = request.Email.Trim();

            if (await userManager.FindByEmailAsync(email) != null)
                return Results.Conflict("Email already exists.");

            if (!await roleManager.RoleExistsAsync(role))
            {
                var roleResult = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!roleResult.Succeeded)
                    return Results.BadRequest(roleResult.Errors);
            }

            var user = new ApplicationUser
            {
                FullName = request.FullName.Trim(),
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(
                user, request.Password);

            if (!createResult.Succeeded)
                return Results.BadRequest(createResult.Errors);

            var roleResult2 = await userManager.AddToRoleAsync(user, role);

            if (!roleResult2.Succeeded)
            {
                await userManager.DeleteAsync(user);
                return Results.BadRequest(roleResult2.Errors);
            }

            return Results.Created(
                $"/api/admin/users/{user.Id}",
                new
                {
                    id = user.Id,
                    fullName = user.FullName,
                    email = user.Email,
                    role
                });
        });

        // PUT: Update user
        group.MapPut("/users/{id}", async (
            string id,
            AdminUpdateUserRequest request,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager) =>
        {
            var user = await userManager.FindByIdAsync(id);

            if (user == null)
                return Results.NotFound("User not found.");

            if (string.IsNullOrWhiteSpace(request.FullName) ||
                string.IsNullOrWhiteSpace(request.Email))
                return Results.BadRequest("Name and email are required.");

            var email = request.Email.Trim();
            var role = request.Role.Trim();

            if (role != "User" && role != "Admin")
                return Results.BadRequest("Invalid role.");

            if (!await roleManager.RoleExistsAsync(role))
                return Results.BadRequest("Role does not exist.");

            var existingUser = await userManager.FindByEmailAsync(email);

            if (existingUser != null && existingUser.Id != id)
                return Results.Conflict("Email already exists.");

            var currentRoles = await userManager.GetRolesAsync(user);

            // Prevent removing the last Admin.
            if (currentRoles.Contains("Admin") && role == "User")
            {
                var admins = await userManager.GetUsersInRoleAsync("Admin");

                if (admins.Count <= 1)
                    return Results.Conflict("Cannot remove the last Admin.");
            }

            user.FullName = request.FullName.Trim();

            var emailResult = await userManager.SetEmailAsync(user, email);

            if (!emailResult.Succeeded)
                return Results.BadRequest(emailResult.Errors);

            var usernameResult = await userManager.SetUserNameAsync(user, email);

            if (!usernameResult.Succeeded)
                return Results.BadRequest(usernameResult.Errors);

            var updateResult = await userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
                return Results.BadRequest(updateResult.Errors);

            // Make sure the user has exactly one selected role.
            var rolesToRemove = currentRoles
                .Where(r => r != role)
                .ToList();

            if (rolesToRemove.Count > 0)
            {
                var removeResult = await userManager.RemoveFromRolesAsync(
                    user, rolesToRemove);

                if (!removeResult.Succeeded)
                    return Results.BadRequest(removeResult.Errors);
            }

            if (!currentRoles.Contains(role))
            {
                var addResult = await userManager.AddToRoleAsync(user, role);

                if (!addResult.Succeeded)
                    return Results.BadRequest(addResult.Errors);
            }

            return Results.Ok(new
            {
                message = "User updated successfully.",
                id = user.Id,
                fullName = user.FullName,
                email = user.Email,
                role
            });
        });

        // DELETE: Delete user and transfer their tasks
        group.MapDelete("/users/{id}", async (
            string id,
            ClaimsPrincipal currentUser,
            UserManager<ApplicationUser> userManager,
            TaskStoreContext db) =>
        {
            var adminId = currentUser.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(adminId))
                return Results.Unauthorized();

            if (id == adminId)
                return Results.Conflict("You cannot delete your own account.");

            var user = await userManager.FindByIdAsync(id);

            if (user == null)
                return Results.NotFound("User not found.");

            var roles = await userManager.GetRolesAsync(user);

            if (roles.Contains("Admin"))
            {
                var admins = await userManager.GetUsersInRoleAsync("Admin");

                if (admins.Count <= 1)
                    return Results.Conflict("Cannot delete the last Admin.");
            }

            await using var transaction =
                await db.Database.BeginTransactionAsync();

            try
            {
                // Transfer tasks to the Admin performing the deletion.
                await db.TaskItems
                    .Where(t => t.UserId == id)
                    .ExecuteUpdateAsync(setters =>
                        setters.SetProperty(t => t.UserId, adminId));

                var deleteResult = await userManager.DeleteAsync(user);

                if (!deleteResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    return Results.BadRequest(deleteResult.Errors);
                }

                await transaction.CommitAsync();

                return Results.Ok(new
                {
                    message = "User deleted. Their tasks were transferred to your account."
                });
            }
            catch
            {
                await transaction.RollbackAsync();

                return Results.Problem(
                    "An error occurred while deleting the user.");
            }
        });
    }
}

// Create user request
public class AdminCreateUserRequest
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = "User";
}

// Update user request
public class AdminUpdateUserRequest
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = "User";
}