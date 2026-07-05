using AiDevPlatform.Application.Interfaces;
using AiDevPlatform.Domain.Entities;
using AiDevPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AiDevPlatform.Infrastructure.Repositories;

public class ProjectRepository : Repository<Project>, IProjectRepository
{
    public ProjectRepository(AppDbContext context) : base(context) { }

    public async Task<IEnumerable<Project>> GetByUserIdAsync(Guid userId)
        => await DbSet.Where(p => p.UserId == userId)
            .Include(p => p.SourceFiles)
            .Include(p => p.AnalysisRuns)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

    public async Task<Project?> GetWithDetailsAsync(Guid id)
        => await DbSet
            .Include(p => p.SourceFiles)
            .Include(p => p.AnalysisRuns)
                .ThenInclude(ar => ar.AgentResults)
            .FirstOrDefaultAsync(p => p.Id == id);
}
