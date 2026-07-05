using AiDevPlatform.Domain.Enums;

namespace AiDevPlatform.Domain.Entities;

public class CodeIssue
{
    public Guid Id { get; set; }
    public Guid AgentResultId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IssueSeverity Severity { get; set; }
    public string? FilePath { get; set; }
    public int? LineNumber { get; set; }

    public AgentResult AgentResult { get; set; } = null!;
}
