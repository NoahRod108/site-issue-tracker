using Microsoft.EntityFrameworkCore;
using SiteIssueTracker.Api.Domain;

namespace SiteIssueTracker.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // Represents the Issues table in the database.
    public DbSet<Issue> Issues => Set<Issue>();
    // Represents the Users table in the database.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configures the Issue entity and its properties.
        var issue = modelBuilder.Entity<Issue>();
        issue.Property(i => i.Title).IsRequired().HasMaxLength(200);
        issue.Property(i => i.Location).HasMaxLength(200);
        issue.Property(i => i.CreatedBy).IsRequired().HasMaxLength(100);
        issue.Property(i => i.Status).HasConversion<string>().HasMaxLength(20);
        issue.HasIndex(i => i.Status);
    }
}