using IssueTracker.Domain.Users;
using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IssueTracker.Infrastructure.Persistence.Configurations;

public sealed class CommentConfiguration : IEntityTypeConfiguration<CommentRow>
{
    public void Configure(EntityTypeBuilder<CommentRow> builder)
    {
        builder.ToTable("bug_comments");

        builder.HasKey(c => c.Id);

        builder.HasIndex(c => c.BugId);

        builder.Property(c => c.AuthorId)
            .HasConversion(
                id => id.Value,
                value => UserId.Create(value).Value);

        builder.Property(c => c.Text)
            .IsRequired()
            .HasMaxLength(4000);
    }
}