
using Microsoft.AspNetCore.Identity;
using WebApplication1.DTOS.AuthDTOs;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.EndPoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth");

        // USER REGISTRATION
        group.MapPost("/register", async (
            RegisterDTO request,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            TokenService tokenService) =>
        {
            // Check whether the email is already registered.
            var existingUser =
                await userManager.FindByEmailAsync(request.Email.Trim());

            if (existingUser != null)
            {
                return Results.Conflict(new
                {
                    message = "An account with this email already exists."
                });
            }

            // Ensure the User role exists.
            if (!await roleManager.RoleExistsAsync("User"))
            {
                var roleResult = await roleManager.CreateAsync(
                    new IdentityRole("User"));

                if (!roleResult.Succeeded)
                {
                    return Results.Problem(
                        "Unable to initialize user role.");
                }
            }

            // Create the user.
            var user = new ApplicationUser
            {
                FullName = request.FullName.Trim(),
                UserName = request.Email.Trim(),
                Email = request.Email.Trim()
            };

            var result = await userManager.CreateAsync(
                user,
                request.Password);

            if (!result.Succeeded)
            {
                return Results.BadRequest(new
                {
                    errors = result.Errors.Select(e => e.Description)
                });
            }

            // Assign the default User role.
            var roleAssignment = await userManager.AddToRoleAsync(
                user,
                "User");

            if (!roleAssignment.Succeeded)
            {
                await userManager.DeleteAsync(user);

                return Results.Problem(
                    "Unable to assign user role.");
            }

            // Retrieve roles and generate JWT token.
            var roles = await userManager.GetRolesAsync(user);

            var token = tokenService.CreateToken(user, roles);

            var role = roles.Contains("Admin")
                ? "Admin"
                : roles.FirstOrDefault() ?? "User";

            return Results.Ok(new
            {
                token,
                user = new
                {
                    id = user.Id,
                    name = user.FullName,
                    email = user.Email,
                    role
                }
            });
        })
        .AllowAnonymous();

        // USER LOGIN
        group.MapPost("/login", async (
            LoginDTO request,
            UserManager<ApplicationUser> userManager,
            TokenService tokenService) =>
        {
            // Find user by email.
            var user = await userManager.FindByEmailAsync(
                request.Email.Trim());

            // Validate credentials.
            if (user == null ||
                !await userManager.CheckPasswordAsync(
                    user, request.Password))
            {
                return Results.Unauthorized();
            }

            // Retrieve the user's actual assigned roles.
            var roles = await userManager.GetRolesAsync(user);

            // Generate JWT containing the user's roles.
            var token = tokenService.CreateToken(user, roles);

            // Prioritize Admin if the user has multiple roles.
            var role = roles.Contains("Admin")
                ? "Admin"
                : roles.FirstOrDefault() ?? "User";

            return Results.Ok(new
            {
                token,
                user = new
                {
                    id = user.Id,
                    name = user.FullName,
                    email = user.Email,
                    role
                }
            });
        })
        .AllowAnonymous();
    }
}