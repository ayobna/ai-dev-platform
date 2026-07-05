namespace AiDevPlatform.Application.DTOs.Projects;

public record ProjectDto(
    Guid Id,
    string Name,
    string? Description,
    string? GitHubUrl,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    int SourceFileCount,
    int AnalysisRunCount);
