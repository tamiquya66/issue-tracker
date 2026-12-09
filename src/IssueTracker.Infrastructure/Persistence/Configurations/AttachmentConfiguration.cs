using IssueTracker.Domain.Users;
using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IssueTracker.Infrastructure.Persistence.Configurations;

public sealed class AttachmentConfiguration : IEntityTypeConfiguration<AttachmentRow>
{
    public void Configure(EntityTypeBuilder<AttachmentRow> builder)
    {
        builder.ToTable("bug_attachments");

        builder.HasKey(a => a.Id);

        builder.HasIndex(a => a.BugId);

        builder.Property(a => a.FileName)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(a => a.MediaType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(a => a.StorageKey)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(a => a.UploadedBy)
            .HasConversion(
                id => id.Value,
                value => UserId.Create(value).Value);
    }
}