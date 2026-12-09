using IssueTracker.Domain.Users;
using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IssueTracker.Infrastructure.Persistence.Configurations;

internal sealed class ProjectMemberConfiguration : IEntityTypeConfiguration<ProjectMemberRow>
{
    public void Configure(EntityTypeBuilder<ProjectMemberRow> builder)
    {
        builder.ToTable("project_members");

        builder.HasKey(pm => new { pm.ProjectId, pm.UserId });

        builder.Property(pm => pm.UserId)
            .HasConversion(
                id => id.Value,
                value => UserId.Create(value).Value);

        builder.Property(pm => pm.Roles)
            .IsRequired();

        builder.Property(pm => pm.IsActive)
            .IsRequired();
    }
}