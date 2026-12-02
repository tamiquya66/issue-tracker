using IssueTracker.Domain.Users;
using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace IssueTracker.Infrastructure.Persistence.Configurations;

internal sealed class BugConfiguration : IEntityTypeConfiguration<BugRow>
{
    public void Configure(EntityTypeBuilder<BugRow> builder)
    {
        builder.ToTable("bugs");
        builder.HasKey(bug => bug.Id);
        var userIds = new ValueConverter<UserId, Guid>(id => id.Value, value => UserId.Create(value).Value);
        builder.Property(bug => bug.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(bug => bug.ProjectId).HasColumnName("project_id");
        builder.Property(bug => bug.Number).HasColumnName("number");
        builder.Property(bug => bug.Key).HasColumnName("key");
        builder.Property(bug => bug.AuthorId).HasColumnName("author_id").HasConversion(userIds);
        builder.Property(bug => bug.AssigneeId).HasColumnName("assignee_id").HasConversion(userIds);
        builder.Property(bug => bug.CreatedAt).HasColumnName("created_at");
        builder.Property(bug => bug.UpdatedAt).HasColumnName("updated_at");
        builder.Property(bug => bug.Status).HasColumnName("status").HasConversion<string>();
        builder.Property(bug => bug.Title).HasColumnName("title");
        builder.Property(bug => bug.Description).HasColumnName("description");
        builder.Property(bug => bug.SoftwareId).HasColumnName("software_id");
        builder.Property(bug => bug.VersionId).HasColumnName("version_id");
        builder.Property(bug => bug.Environment).HasColumnName("environment");
        builder.Property(bug => bug.ReproductionSteps).HasColumnName("reproduction_steps").HasColumnType("text[]");
        builder.Property(bug => bug.ExpectedResult).HasColumnName("expected_result");
        builder.Property(bug => bug.ActualResult).HasColumnName("actual_result");
        builder.Property(bug => bug.Severity).HasColumnName("severity");
        builder.Property(bug => bug.Plan).HasColumnName("plan").HasColumnType("jsonb");
        builder.Property(bug => bug.CurrentFixAttempt).HasColumnName("current_fix_attempt").HasColumnType("jsonb");
        builder.Property(bug => bug.History).HasColumnName("history").HasColumnType("jsonb");
        builder.Property(bug => bug.Revision).HasColumnName("revision").IsConcurrencyToken();
        builder.HasIndex(bug => new { bug.ProjectId, bug.Number }).IsUnique();

        builder.HasOne<ProjectRow>().WithMany().HasForeignKey(bug => bug.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<SoftwareRow>().WithMany()
            .HasForeignKey(bug => new { bug.ProjectId, bug.SoftwareId })
            .HasPrincipalKey(software => new { software.ProjectId, software.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<SoftwareVersionRow>().WithMany()
            .HasForeignKey(bug => new { bug.SoftwareId, bug.VersionId })
            .HasPrincipalKey(version => new { version.SoftwareId, version.Id })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<User>().WithMany().HasForeignKey(bug => bug.AuthorId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<User>().WithMany().HasForeignKey(bug => bug.AssigneeId).OnDelete(DeleteBehavior.NoAction);
    }
}
