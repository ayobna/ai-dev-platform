using AiDevPlatform.Domain.Enums;

namespace AiDevPlatform.Domain.Entities;

public class GeneratedDocumentation
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public Guid? AgentResultId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DocumentationType DocType { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Project Project { get; set; } = null!;
    public AgentResult? AgentResult { get; set; }
}
