using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Identity;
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
            .GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Database connection string is missing.");

        MigrateLegacyDatabase(connectionString);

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

        if (File.Exists(productionPath))
        {
            Console.WriteLine(
                "Production.db already exists. No transfer needed.");
            return;
        }

        if (!File.Exists(legacyPath))
        {
            Console.WriteLine(
                "No existing TaskStore.db found. Creating a new database.");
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

        Console.WriteLine(
            "Successfully transferred TaskStore.db to Production.db.");
    }

    public static async Task SeedAdminAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var services = scope.ServiceProvider;

        var roleManager =
            services.GetRequiredService<RoleManager<IdentityRole>>();

        var userManager =
            services.GetRequiredService<UserManager<ApplicationUser>>();

        var configuration =
            services.GetRequiredService<IConfiguration>();

        const string adminRole = "Admin";
        const string adminEmail = "admin@taskmanager.com";

        // Create Admin role if it doesn't exist.
        if (!await roleManager.RoleExistsAsync(adminRole))
        {
            var roleResult = await roleManager.CreateAsync(
                new IdentityRole(adminRole));

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        roleResult.Errors.Select(e => e.Description)));
            }
        }

        // Find the existing Admin account.
        var adminUser =
            await userManager.FindByEmailAsync(adminEmail);

        var adminPassword = configuration["Admin:Password"];

        // Create the Admin account if it doesn't exist.
        if (adminUser == null)
        {
            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException(
                    "Admin:Password must be configured to create the Admin account.");
            }

            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "System Administrator",
                EmailConfirmed = true
            };

            var createResult = await userManager.CreateAsync(
                adminUser,
                adminPassword);

            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        createResult.Errors.Select(e => e.Description)));
            }

            Console.WriteLine("Admin account created.");
        }

        // Reset the Admin password only when explicitly requested.
        if (configuration.GetValue<bool>("Admin:ResetPassword"))
        {
            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException(
                    "Admin:Password must be configured to reset the Admin password.");
            }

            var resetToken =
                await userManager.GeneratePasswordResetTokenAsync(adminUser);

            var resetResult = await userManager.ResetPasswordAsync(
                adminUser,
                resetToken,
                adminPassword);

            if (!resetResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        resetResult.Errors.Select(e => e.Description)));
            }

            Console.WriteLine("Admin password successfully reset.");
        }

        // Assign the Admin role if the account doesn't already have it.
        if (!await userManager.IsInRoleAsync(adminUser, adminRole))
        {
            var roleResult = await userManager.AddToRoleAsync(
                adminUser,
                adminRole);

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        roleResult.Errors.Select(e => e.Description)));
            }
        }

        Console.WriteLine("Admin account is ready.");
    }
}