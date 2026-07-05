using AiDevPlatform.Domain.Entities;

namespace AiDevPlatform.Application.Interfaces;

public interface IProjectRepository : IRepository<Project>
{
    Task<IEnumerable<Project>> GetByUserIdAsync(Guid userId);
    Task<Project?> GetWithDetailsAsync(Guid id);
}
