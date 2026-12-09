using IssueTracker.Domain.Users;
using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IssueTracker.Infrastructure.Persistence.Configurations;

public sealed class ProjectInvitationConfiguration : IEntityTypeConfiguration<ProjectInvitationRow>
{
    public void Configure(EntityTypeBuilder<ProjectInvitationRow> builder)
    {
        builder.ToTable("project_invitations");

        builder.HasKey(i => i.Id);

        builder.HasIndex(i => new { i.InviteeId, i.Status });
        builder.HasIndex(i => i.ProjectId);

        builder.Property(i => i.InviterId)
            .HasConversion(
                id => id.Value,
                value => UserId.Create(value).Value);

        builder.Property(i => i.InviteeId)
            .HasConversion(
                id => id.Value,
                value => UserId.Create(value).Value);

        builder.Property(i => i.Roles)
            .IsRequired();

        builder.Property(i => i.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
    }
}