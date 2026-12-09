using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.DTOS.TaskDTOS;
using WebApplication1.Models;

namespace WebApplication1.EndPoints;

public static class TaskEndPoints
{
    public static void MapTaskEndpoints(this WebApplication app)
    {
        const string endpointName = "GetTask";

        var group = app.MapGroup("/tasks");

        // GET: Retrieve all tasks
        group.MapGet("", async (TaskStoreContext dbContext) =>
        {
            var tasks = await dbContext.TaskItems
                .Include(t => t.User)
                .Include(t => t.Category)
                .Select(t => new TaskDTO
                {
                    Id = t.Id,
                    TaskName = t.TaskName,
                    UserName = t.User!.UserName ?? "",
                    Category = t.Category!.Name,
                    DueDate = t.DueDate,
                    Priority = t.Priority,
                    Status = t.Status
                })
                .ToListAsync();

            return Results.Ok(tasks);
        });

        // GET: Retrieve a task by ID
        group.MapGet("/{id}", async (int id, TaskStoreContext dbContext) =>
        {
            var task = await dbContext.TaskItems
                .Include(t => t.User)
                .Include(t => t.Category)
                .Where(t => t.Id == id)
                .Select(t => new TaskDTO
                {
                    Id = t.Id,
                    TaskName = t.TaskName,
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

        // POST: Create a task
        group.MapPost("", async (
            CreateTaskDTO newTask,
            TaskStoreContext dbContext) =>
        {
            var user = await dbContext.ApplicationUsers
                .FirstOrDefaultAsync(u => u.UserName == newTask.UserName);

            if (user == null)
                return Results.BadRequest("User does not exist.");

            var category = await dbContext.Categories
                .FirstOrDefaultAsync(c => c.Name == newTask.Category);

            if (category == null)
                return Results.BadRequest("Category does not exist.");

            if (newTask.Priority == null || newTask.Status == null)
                return Results.BadRequest("Priority and status are required.");

            var task = new TaskItem
            {
                TaskName = newTask.TaskName,
                DueDate = newTask.DueDate,
                UserId = user.Id,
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
                UserName = user.UserName ?? "",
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

        // PUT: Update a task
        group.MapPut("/{id}", async (
            int id,
            UpdateTaskDTO updateTask,
            TaskStoreContext dbContext) =>
        {
            var task = await dbContext.TaskItems
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return Results.NotFound();

            var category = await dbContext.Categories
                .FirstOrDefaultAsync(c => c.Name == updateTask.Category);

            if (category == null)
                return Results.BadRequest("Category does not exist.");

            if (updateTask.Priority == null || updateTask.Status == null)
                return Results.BadRequest("Priority and status are required.");

            task.TaskName = updateTask.TaskName;
            task.DueDate = updateTask.DueDate;
            task.CategoryId = category.Id;
            task.Priority = updateTask.Priority.Value;
            task.Status = updateTask.Status.Value;

            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        });

        // DELETE: Delete a task
        group.MapDelete("/{id}", async (
            int id,
            TaskStoreContext dbContext) =>
        {
            var task = await dbContext.TaskItems
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
                return Results.NotFound();

            dbContext.TaskItems.Remove(task);

            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}