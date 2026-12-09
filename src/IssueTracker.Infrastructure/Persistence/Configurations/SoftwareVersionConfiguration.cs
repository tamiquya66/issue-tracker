using IssueTracker.Domain.Softwares;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IssueTracker.Infrastructure.Persistence.Configurations;

public class SoftwareVersionConfiguration : IEntityTypeConfiguration<SoftwareVersion>
{
    public void Configure(EntityTypeBuilder<SoftwareVersion> builder)
    {
        builder.ToTable("SoftwareVersions");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.VersionNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Ignore(v => v.IsReleased);
    }
}