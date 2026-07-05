using AiDevPlatform.Application.DTOs.Projects;
using AiDevPlatform.Application.Interfaces;
using AiDevPlatform.Domain.Entities;

namespace AiDevPlatform.Infrastructure.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;

    public ProjectService(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    public async Task<ProjectDto> CreateAsync(Guid userId, CreateProjectDto dto)
    {
        var project = new Project
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = dto.Name,
            Description = dto.Description,
            GitHubUrl = dto.GitHubUrl,
            CreatedAt = DateTime.UtcNow
        };

        await _projectRepository.AddAsync(project);
        return MapToDto(project);
    }

    public async Task<ProjectDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var project = await _projectRepository.GetWithDetailsAsync(id);
        if (project == null || project.UserId != userId) return null;
        return MapToDto(project);
    }

    public async Task<IEnumerable<ProjectDto>> GetAllByUserAsync(Guid userId)
    {
        var projects = await _projectRepository.GetByUserIdAsync(userId);
        return projects.Select(MapToDto);
    }

    public async Task<ProjectDto> UpdateAsync(Guid id, Guid userId, UpdateProjectDto dto)
    {
        var project = await _projectRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Project not found.");

        if (project.UserId != userId)
            throw new UnauthorizedAccessException("Access denied.");

        if (dto.Name != null) project.Name = dto.Name;
        if (dto.Description != null) project.Description = dto.Description;
        if (dto.GitHubUrl != null) project.GitHubUrl = dto.GitHubUrl;
        project.UpdatedAt = DateTime.UtcNow;

        await _projectRepository.UpdateAsync(project);
        return MapToDto(project);
    }

    public async Task DeleteAsync(Guid id, Guid userId)
    {
        var project = await _projectRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Project not found.");

        if (project.UserId != userId)
            throw new UnauthorizedAccessException("Access denied.");

        await _projectRepository.DeleteAsync(project);
    }

    private static ProjectDto MapToDto(Project project) => new(
        project.Id,
        project.Name,
        project.Description,
        project.GitHubUrl,
        project.CreatedAt,
        project.UpdatedAt,
        project.SourceFiles?.Count ?? 0,
        project.AnalysisRuns?.Count ?? 0);
}
