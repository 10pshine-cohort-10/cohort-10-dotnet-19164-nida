using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class TaskStoreContext(
        DbContextOptions<TaskStoreContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<TaskItem> TaskItems => Set<TaskItem>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Preserve the existing users table name.
            modelBuilder.Entity<ApplicationUser>()
                .ToTable("ApplicationUsers");

            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.User)
                .WithMany(u => u.TasksItems)
                .HasForeignKey(t => t.UserId);

            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.Category)
                .WithMany(c => c.Tasks)
                .HasForeignKey(t => t.CategoryId);
        }
    }
}