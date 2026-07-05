using AiDevPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AiDevPlatform.Infrastructure.Data.Configurations;

public class AnalysisRunConfiguration : IEntityTypeConfiguration<AnalysisRun>
{
    public void Configure(EntityTypeBuilder<AnalysisRun> builder)
    {
        builder.HasKey(ar => ar.Id);
        builder.Property(ar => ar.TriggerType).HasMaxLength(50);

        builder.HasMany(ar => ar.AgentResults)
            .WithOne(r => r.AnalysisRun)
            .HasForeignKey(r => r.AnalysisRunId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
