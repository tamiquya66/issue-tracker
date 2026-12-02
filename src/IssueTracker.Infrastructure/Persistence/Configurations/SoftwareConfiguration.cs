using IssueTracker.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IssueTracker.Infrastructure.Persistence.Configurations;

internal sealed class SoftwareConfiguration : IEntityTypeConfiguration<SoftwareRow>
{
    public void Configure(EntityTypeBuilder<SoftwareRow> builder)
    {
        builder.ToTable("software");
        builder.HasKey(software => software.Id);
        builder.Property(software => software.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(software => software.ProjectId).HasColumnName("project_id");
        builder.Property(software => software.Name).HasColumnName("name");
        builder.HasAlternateKey(software => new { software.ProjectId, software.Id });
        builder.HasOne<ProjectRow>().WithMany().HasForeignKey(software => software.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class SoftwareVersionConfiguration : IEntityTypeConfiguration<SoftwareVersionRow>
{
    public void Configure(EntityTypeBuilder<SoftwareVersionRow> builder)
    {
        builder.ToTable("software_versions");
        builder.HasKey(version => version.Id);
        builder.Property(version => version.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(version => version.SoftwareId).HasColumnName("software_id");
        builder.Property(version => version.Number).HasColumnName("number");
        builder.HasAlternateKey(version => new { version.SoftwareId, version.Id });
        builder.HasIndex(version => new { version.SoftwareId, version.Number }).IsUnique();
        builder.HasOne<SoftwareRow>().WithMany().HasForeignKey(version => version.SoftwareId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
