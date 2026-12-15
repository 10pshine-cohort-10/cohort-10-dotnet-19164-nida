using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using WebApplication1.Models;

namespace WebApplication1.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<TaskStoreContext>();

        dbContext.Database.Migrate();
    }

    public static void AddTaskStoreDb(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration
            .GetConnectionString("DefaultConnection");

        // Transfer the old database if the new one doesn't exist.
        MigrateLegacyDatabase(connectionString!);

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

    private static void MigrateLegacyDatabase(string connectionString)
    {
        var connectionBuilder =
            new SqliteConnectionStringBuilder(connectionString);

        var productionDataSource = connectionBuilder.DataSource;

        if (string.IsNullOrWhiteSpace(productionDataSource) ||
            productionDataSource == ":memory:")
        {
            return;
        }

        var productionPath = Path.GetFullPath(productionDataSource);

        var directory = Path.GetDirectoryName(productionPath)!;

        var legacyPath = Path.Combine(directory, "TaskStore.db");

        // Do not overwrite an existing Production.db.
        if (File.Exists(productionPath))
        {
            Console.WriteLine("Production.db already exists. No transfer needed.");
            return;
        }

        if (!File.Exists(legacyPath))
        {
            Console.WriteLine("No existing TaskStore.db found. Creating a new database.");
            return;
        }

        using var source = new SqliteConnection(
            new SqliteConnectionStringBuilder
            {
                DataSource = legacyPath,
                Mode = SqliteOpenMode.ReadWrite
            }.ToString());

        using var destination = new SqliteConnection(
            new SqliteConnectionStringBuilder
            {
                DataSource = productionPath,
                Mode = SqliteOpenMode.ReadWriteCreate
            }.ToString());

        source.Open();
        destination.Open();

        source.BackupDatabase(destination);

        Console.WriteLine("Successfully transferred TaskStore.db to Production.db.");
    }
}