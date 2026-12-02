using IssueTracker.Domain.Users;
using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IssueTracker.Infrastructure.Persistence.Configurations;

internal sealed class ProjectConfiguration : IEntityTypeConfiguration<ProjectRow>
{
    public void Configure(EntityTypeBuilder<ProjectRow> builder)
    {
        builder.ToTable("projects");
        builder.HasKey(project => project.Id);
        builder.Property(project => project.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(project => project.Name).HasColumnName("name");
        builder.Property(project => project.Key).HasColumnName("key");
        builder.Property(project => project.Description).HasColumnName("description");
        builder.Property(project => project.LastBugNumber).HasColumnName("last_bug_number");
        builder.HasIndex(project => project.Key).IsUnique().HasDatabaseName("projects_key_key");
    }
}

internal sealed class ProjectMemberConfiguration : IEntityTypeConfiguration<ProjectMemberRow>
{
    public void Configure(EntityTypeBuilder<ProjectMemberRow> builder)
    {
        builder.ToTable("project_members");
        builder.HasKey(member => new { member.ProjectId, member.UserId });
        builder.Property(member => member.ProjectId).HasColumnName("project_id");
        builder.Property(member => member.UserId).HasColumnName("user_id")
            .HasConversion(id => id.Value, value => UserId.Create(value).Value);
        builder.Property(member => member.Roles).HasColumnName("roles").HasColumnType("text[]");
        builder.Property(member => member.IsActive).HasColumnName("is_active");
        builder.HasOne<ProjectRow>().WithMany().HasForeignKey(member => member.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<User>().WithMany().HasForeignKey(member => member.UserId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
