using Microsoft.EntityFrameworkCore;
using TestProject.Models;

namespace TestProject.DBContext;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Employee> Employees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "Creator" },
            new Role { Id = 2, Name = "Editor" },
            new Role { Id = 3, Name = "Deleter" }
        );

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "user_create", RoleId = 1 },
            new User { Id = 2, Name = "user_edit", RoleId = 2 },
            new User { Id = 3, Name = "user_delete", RoleId = 3 }
        );
    }
}