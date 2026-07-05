using AiDevPlatform.Domain.Enums;

namespace AiDevPlatform.Domain.Entities;

public class AnalysisRun
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public AnalysisStatus Status { get; set; } = AnalysisStatus.Pending;
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public string? TriggerType { get; set; }

    public Project Project { get; set; } = null!;
    public ICollection<AgentResult> AgentResults { get; set; } = new List<AgentResult>();
}
