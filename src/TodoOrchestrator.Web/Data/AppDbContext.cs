using Microsoft.EntityFrameworkCore;
using TodoOrchestrator.Web.Models;

namespace TodoOrchestrator.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TodoCategory> Categories => Set<TodoCategory>();
    public DbSet<TodoItem> Items => Set<TodoItem>();
    public DbSet<Agent> Agents => Set<Agent>();
    public DbSet<LlmSettings> LlmSettings => Set<LlmSettings>();
    public DbSet<LinkedInSettings> LinkedInSettings => Set<LinkedInSettings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TodoCategory>()
            .HasIndex(c => c.Name)
            .IsUnique();

        modelBuilder.Entity<Agent>()
            .HasIndex(a => a.Name)
            .IsUnique();

        modelBuilder.Entity<TodoItem>()
            .HasOne(i => i.Category)
            .WithMany(c => c.Items)
            .HasForeignKey(i => i.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<TodoItem>()
            .HasOne(i => i.AssignedAgent)
            .WithMany(a => a.AssignedItems)
            .HasForeignKey(i => i.AssignedAgentId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
