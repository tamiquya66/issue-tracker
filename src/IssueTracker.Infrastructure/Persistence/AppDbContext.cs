using IssueTracker.Domain.Users;
using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    internal DbSet<ProjectRow> Projects => Set<ProjectRow>();
    internal DbSet<ProjectMemberRow> ProjectMembers => Set<ProjectMemberRow>();
    internal DbSet<SoftwareRow> Software => Set<SoftwareRow>();
    internal DbSet<SoftwareVersionRow> SoftwareVersions => Set<SoftwareVersionRow>();
    internal DbSet<BugRow> Bugs => Set<BugRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
