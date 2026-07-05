using AiDevPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AiDevPlatform.Infrastructure.Data.Configurations;

public class AgentResultConfiguration : IEntityTypeConfiguration<AgentResult>
{
    public void Configure(EntityTypeBuilder<AgentResult> builder)
    {
        builder.HasKey(ar => ar.Id);

        builder.HasMany(ar => ar.CodeIssues)
            .WithOne(ci => ci.AgentResult)
            .HasForeignKey(ci => ci.AgentResultId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(ar => ar.Recommendations)
            .WithOne(r => r.AgentResult)
            .HasForeignKey(r => r.AgentResultId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
