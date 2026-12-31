using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebApplication1.Data;
using WebApplication1.DTOS.TaskDTOS;
using WebApplication1.Models;

namespace WebApplication1.EndPoints;

public static class TaskEndPoints
{
    public static void MapTaskEndpoints(this WebApplication app)
    {
        const string endpointName = "GetTask";

        var group = app.MapGroup("/api/tasks")
            .RequireAuthorization();

        // GET: Retrieve all tasks belonging to the current user.
        // Admins can retrieve all tasks.
        group.MapGet("", async (
            ClaimsPrincipal currentUser,
            TaskStoreContext dbContext) =>
        {
            var userId = currentUser.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Results.Unauthorized();

            var isAdmin = currentUser.IsInRole("Admin");

            var query = dbContext.TaskItems.AsQueryable();

            if (!isAdmin)
                query = query.Where(t => t.UserId == userId);

            var tasks = await query
                .Select(t => new TaskDTO
                {
                    Id = t.Id,
                    TaskName = t.TaskName,
                    Description = t.Description,
                    UserName = t.User!.FullName,
                    Category = t.Category!.Name,
                    DueDate = t.DueDate,
                    Priority = t.Priority,
                    Status = t.Status
                })
                .ToListAsync();

            return Results.Ok(tasks);
        });

        // GET: Retrieve one task.
        // Only its owner or an Admin can access it.
        group.MapGet("/{id}", async (
            int id,
            ClaimsPrincipal currentUser,
            TaskStoreContext dbContext) =>
        {
            var userId = currentUser.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Results.Unauthorized();

            var isAdmin = currentUser.IsInRole("Admin");

            var query = dbContext.TaskItems
                .Where(t => t.Id == id);

            if (!isAdmin)
                query = query.Where(t => t.UserId == userId);

            var task = await query
                .Select(t => new TaskDTO
                {
                    Id = t.Id,
                    TaskName = t.TaskName,
                    Description = t.Description,
                    UserName = t.User!.UserName ?? "",
                    Category = t.Category!.Name,
                    DueDate = t.DueDate,
                    Priority = t.Priority,
                    Status = t.Status
                })
                .FirstOrDefaultAsync();

            if (task == null)
                return Results.NotFound();

            return Results.Ok(task);
        }).WithName(endpointName);

        // POST: Create a task.
        // Regular users can only assign tasks to themselves.
        // Admins can assign tasks to other existing users.
        group.MapPost("", async (
            CreateTaskDTO newTask,
            ClaimsPrincipal currentUser,
            TaskStoreContext dbContext,
            UserManager<ApplicationUser> userManager) =>
        {
            var userId = currentUser.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Results.Unauthorized();

            var isAdmin = currentUser.IsInRole("Admin");

            var currentUserAccount = await userManager.FindByIdAsync(userId);

            if (currentUserAccount == null)
                return Results.Unauthorized();

            // Default assignment is the currently logged-in user.
            var assignedUser = currentUserAccount;

            // Only Admins can choose another user.
            if (isAdmin && !string.IsNullOrWhiteSpace(newTask.UserId))
            {
                assignedUser = await userManager.FindByIdAsync(newTask.UserId);

                if (assignedUser == null)
                    return Results.BadRequest("Assigned user does not exist.");
            }

            var category = await dbContext.Categories
                .FirstOrDefaultAsync(c => c.Name == newTask.Category);

            if (category == null)
                return Results.BadRequest("Category does not exist.");

            if (newTask.Priority == null || newTask.Status == null)
                return Results.BadRequest("Priority and status are required.");

            var task = new TaskItem
            {
                TaskName = newTask.TaskName,
                Description = newTask.Description,
                DueDate = newTask.DueDate,
                UserId = assignedUser.Id,
                CategoryId = category.Id,
                Priority = newTask.Priority.Value,
                Status = newTask.Status.Value
            };

            dbContext.TaskItems.Add(task);

            await dbContext.SaveChangesAsync();

            var result = new TaskDTO
            {
                Id = task.Id,
                TaskName = task.TaskName,
                Description = task.Description,
                UserName = assignedUser.UserName ?? "",
                Category = category.Name,
                DueDate = task.DueDate,
                Priority = task.Priority,
                Status = task.Status
            };

            return Results.CreatedAtRoute(
                endpointName,
                new { id = task.Id },
                result
            );
        });

        // PUT: Update a task.
        // Owners and Admins can edit it.
        // Only Admins can reassign it.
        group.MapPut("/{id}", async (
            int id,
            UpdateTaskDTO updateTask,
            ClaimsPrincipal currentUser,
            TaskStoreContext dbContext,
            UserManager<ApplicationUser> userManager) =>
        {
            var userId = currentUser.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Results.Unauthorized();

            var isAdmin = currentUser.IsInRole("Admin");

            var task = await dbContext.TaskItems
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return Results.NotFound();

            if (!isAdmin && task.UserId != userId)
                return Results.NotFound();

            var category = await dbContext.Categories
                .FirstOrDefaultAsync(c => c.Name == updateTask.Category);

            if (category == null)
                return Results.BadRequest("Category does not exist.");

            if (updateTask.Priority == null || updateTask.Status == null)
                return Results.BadRequest("Priority and status are required.");

            // Only Admins can change task ownership.
            if (isAdmin && !string.IsNullOrWhiteSpace(updateTask.UserId))
            {
                var assignedUser = await userManager.FindByIdAsync(updateTask.UserId);

                if (assignedUser == null)
                    return Results.BadRequest("Assigned user does not exist.");

                task.UserId = assignedUser.Id;
            }

            task.TaskName = updateTask.TaskName;
            task.Description = updateTask.Description;
            task.DueDate = updateTask.DueDate;
            task.CategoryId = category.Id;
            task.Priority = updateTask.Priority.Value;
            task.Status = updateTask.Status.Value;

            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        });

        // DELETE: Delete a task owned by the current user or Admin.
        group.MapDelete("/{id}", async (
            int id,
            ClaimsPrincipal currentUser,
            TaskStoreContext dbContext) =>
        {
            var userId = currentUser.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Results.Unauthorized();

            var isAdmin = currentUser.IsInRole("Admin");

            var task = await dbContext.TaskItems
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return Results.NotFound();

            if (!isAdmin && task.UserId != userId)
                return Results.NotFound();

            dbContext.TaskItems.Remove(task);

            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}