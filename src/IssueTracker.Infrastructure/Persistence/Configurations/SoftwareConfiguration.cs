using IssueTracker.Domain.Softwares;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IssueTracker.Infrastructure.Persistence.Configurations;

public class SoftwareConfiguration : IEntityTypeConfiguration<Software>
{
    public void Configure(EntityTypeBuilder<Software> builder)
    {
        builder.ToTable("Software");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(s => s.Description)
            .HasMaxLength(2000);

        builder.Property(s => s.RepositoryUrl)
            .HasMaxLength(500);

        builder.Property(s => s.Environment)
            .HasMaxLength(100);

        builder.HasMany(s => s.Versions)
            .WithOne()
            .HasForeignKey(v => v.SoftwareId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}