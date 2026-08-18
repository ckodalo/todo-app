using Microsoft.EntityFrameworkCore;
using TodoOrchestrator.Web.Models;

namespace TodoOrchestrator.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TodoCategory> Categories => Set<TodoCategory>();
    public DbSet<TodoItem> Items => Set<TodoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TodoCategory>()
            .HasIndex(c => c.Name)
            .IsUnique();

        modelBuilder.Entity<TodoItem>()
            .HasOne(i => i.Category)
            .WithMany(c => c.Items)
            .HasForeignKey(i => i.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
