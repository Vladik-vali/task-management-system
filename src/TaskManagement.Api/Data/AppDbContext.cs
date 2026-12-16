using Microsoft.EntityFrameworkCore;
using TaskManagement.Contracts.Entities;

namespace TaskManagement.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<TaskItem> Tasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Настраиваем уникальный индекс для названия проекта
        modelBuilder.Entity<Project>()
            .HasIndex(p => p.Title)
            .IsUnique();
        // Уникальный индекс для имени пользователя
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Name)
            .IsUnique();
    }
}
