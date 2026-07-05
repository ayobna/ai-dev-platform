namespace AiDevPlatform.Application.DTOs.Projects;

public record CreateProjectDto(string Name, string? Description, string? GitHubUrl);
