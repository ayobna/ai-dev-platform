using AiDevPlatform.Application.DTOs.Projects;

namespace AiDevPlatform.Application.Interfaces;

public interface IProjectService
{
    Task<ProjectDto> CreateAsync(Guid userId, CreateProjectDto dto);
    Task<ProjectDto?> GetByIdAsync(Guid id, Guid userId);
    Task<IEnumerable<ProjectDto>> GetAllByUserAsync(Guid userId);
    Task<ProjectDto> UpdateAsync(Guid id, Guid userId, UpdateProjectDto dto);
    Task DeleteAsync(Guid id, Guid userId);
}
