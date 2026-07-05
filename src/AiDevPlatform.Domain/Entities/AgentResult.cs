using AiDevPlatform.Domain.Enums;

namespace AiDevPlatform.Domain.Entities;

public class AgentResult
{
    public Guid Id { get; set; }
    public Guid AnalysisRunId { get; set; }
    public AgentType AgentType { get; set; }
    public AgentResultStatus Status { get; set; } = AgentResultStatus.Pending;
    public string? RawOutput { get; set; }
    public string? ParsedOutput { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public AnalysisRun AnalysisRun { get; set; } = null!;
    public ICollection<CodeIssue> CodeIssues { get; set; } = new List<CodeIssue>();
    public ICollection<Recommendation> Recommendations { get; set; } = new List<Recommendation>();
}
