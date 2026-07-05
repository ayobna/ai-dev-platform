using AiDevPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AiDevPlatform.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<SourceFile> SourceFiles => Set<SourceFile>();
    public DbSet<AnalysisRun> AnalysisRuns => Set<AnalysisRun>();
    public DbSet<AgentResult> AgentResults => Set<AgentResult>();
    public DbSet<CodeIssue> CodeIssues => Set<CodeIssue>();
    public DbSet<Recommendation> Recommendations => Set<Recommendation>();
    public DbSet<GeneratedDocumentation> GeneratedDocumentations => Set<GeneratedDocumentation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
