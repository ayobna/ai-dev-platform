using AiDevPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AiDevPlatform.Infrastructure.Data.Configurations;

public class CodeIssueConfiguration : IEntityTypeConfiguration<CodeIssue>
{
    public void Configure(EntityTypeBuilder<CodeIssue> builder)
    {
        builder.HasKey(ci => ci.Id);
        builder.Property(ci => ci.Title).HasMaxLength(500).IsRequired();
        builder.Property(ci => ci.Description).IsRequired();
        builder.Property(ci => ci.FilePath).HasMaxLength(1000);
    }
}
