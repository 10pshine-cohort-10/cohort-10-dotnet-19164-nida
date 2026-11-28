using WebApplication1.DTOS.TaskDTOS;
using WebApplication1.Models.Enums;

namespace WebApplication1.EndPoints;

public static class TaskEndPoints
{
    // Temporary in-memory storage - test data
    private static readonly List<TaskDTO> tasks =
    [
        new TaskDTO
        {
            Id = 1,
            TaskName = "Learn ASP.NET Core",
            UserName = "Nida",
            Category = "Learning",
            DueDate = new DateOnly(2026, 12, 1),
            Priority = TaskPriority.High,
            IsCompleted = false
        },

        new TaskDTO
        {
            Id = 2,
            TaskName = "Complete internship assignment",
            UserName = "Nida",
            Category = "Work",
            DueDate = new DateOnly(2026, 12, 5),
            Priority = TaskPriority.Medium,
            IsCompleted = false
        },

        new TaskDTO
        {
            Id = 3,
            TaskName = "Practice CRUD operations",
            UserName = "Ali",
            Category = "Development",
            DueDate = new DateOnly(2026, 11, 28),
            Priority = TaskPriority.Low,
            IsCompleted = true
        }
    ];

    // Shared synchronization object
    private static readonly object tasksLock = new();

    public static void MapTaskEndpoints(this WebApplication app)
    {
        const string endpointName = "GetTask";

        var group = app.MapGroup("/tasks");

        // GET: Retrieve all tasks
        group.MapGet("", () =>
        {
            List<TaskDTO> snapshot;

            lock (tasksLock)
            {
                snapshot = tasks.ToList();
            }

            return Results.Ok(snapshot);
        });

        // GET: Retrieve a task by ID
        group.MapGet("/{id}", (int id) =>
        {
            TaskDTO? task;

            lock (tasksLock)
            {
                task = tasks.Find(task => task.Id == id);
            }

            if (task == null)
                return Results.NotFound();

            return Results.Ok(task);
        }).WithName(endpointName);

        // POST: Create a task
        group.MapPost("", (CreateTaskDTO newTask) =>
        {
            TaskDTO task;

            lock (tasksLock)
            {
                task = new TaskDTO
                {
                    Id = tasks.Count == 0
                        ? 1
                        : tasks.Max(t => t.Id) + 1,

                    TaskName = newTask.TaskName,
                    UserName = newTask.UserName,
                    Category = newTask.Category,
                    DueDate = newTask.DueDate,
                    Priority = newTask.Priority ?? TaskPriority.Medium,
                    IsCompleted = newTask.IsCompleted
                };

                tasks.Add(task);
            }

            return Results.CreatedAtRoute(
                endpointName,
                new { id = task.Id },
                task
            );
        });

        // PUT: Update a task
        group.MapPut("/{id}", (int id, UpdateTaskDTO updateTask) =>
        {
            lock (tasksLock)
            {
                var index = tasks.FindIndex(task => task.Id == id);

                if (index == -1)
                    return Results.NotFound();

                tasks[index] = new TaskDTO
                {
                    Id = id,
                    TaskName = updateTask.TaskName,
                    UserName = updateTask.UserName,
                    Category = tasks[index].Category,
                    DueDate = updateTask.DueDate,
                    Priority = updateTask.Priority,
                    IsCompleted = updateTask.IsCompleted
                        ?? tasks[index].IsCompleted
                };

                return Results.NoContent();
            }
        });

        // DELETE: Delete a task
        group.MapDelete("/{id}", (int id) =>
        {
            TaskDTO? task;

            lock (tasksLock)
            {
                task = tasks.Find(task => task.Id == id);

                if (task == null)
                    return Results.NotFound();

                tasks.Remove(task);
            }

            return Results.Ok(task);
        });
    }
}