using IssueTracker.Domain.Users;
using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IssueTracker.Infrastructure.Persistence.Configurations;

public sealed class BugConfiguration : IEntityTypeConfiguration<BugRow>
{
    public void Configure(EntityTypeBuilder<BugRow> builder)
    {
        builder.ToTable("bugs");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Key)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(b => b.Key)
            .IsUnique();

        builder.HasIndex(b => b.ProjectId);

        builder.Property(b => b.AuthorId)
            .HasConversion(
                id => id.Value,
                value => UserId.Create(value).Value);

        builder.Property(b => b.AssigneeId)
            .HasConversion(
                id => id.HasValue ? id.Value.Value : (Guid?)null,
                value => value.HasValue ? UserId.Create(value.Value).Value : null);

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(b => b.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(b => b.Description)
            .IsRequired();

        builder.Property(b => b.ReproductionSteps)
            .IsRequired();

        builder.Property(b => b.ExpectedResult)
            .IsRequired();

        builder.Property(b => b.ActualResult)
            .IsRequired();

        builder.Property(b => b.Severity)
            .IsRequired()
            .HasMaxLength(32);

        builder.Property(b => b.History)
            .IsRequired();
    }
}