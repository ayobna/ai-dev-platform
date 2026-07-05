using AiDevPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AiDevPlatform.Infrastructure.Data.Configurations;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).HasMaxLength(200).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(2000);
        builder.Property(p => p.GitHubUrl).HasMaxLength(500);

        builder.HasMany(p => p.SourceFiles)
            .WithOne(sf => sf.Project)
            .HasForeignKey(sf => sf.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.AnalysisRuns)
            .WithOne(ar => ar.Project)
            .HasForeignKey(ar => ar.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.GeneratedDocumentations)
            .WithOne(gd => gd.Project)
            .HasForeignKey(gd => gd.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
