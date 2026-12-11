using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService
        <TaskStoreContext>();

        dbContext.Database.Migrate();

    }
    public static void AddTaskStoreDb(this WebApplicationBuilder builder)
    {
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddScoped<TaskStoreContext>();
builder.Services.AddDbContext<TaskStoreContext>(options =>
    options.UseSqlite(connectionString)
        .UseSeeding((context, _) =>
        {
            if (!context.Set<Category>().Any())
            {
                context.Set<Category>().AddRange(
                    new Category { Name = "Work" },
                    new Category { Name = "Personal" },
                    new Category { Name = "Education" },
                    new Category { Name = "Health" },
                    new Category { Name = "Other" }
                );

                context.SaveChanges();
            }
        }));

    }
}