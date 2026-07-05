using AiDevPlatform.Domain.Enums;

namespace AiDevPlatform.Domain.Entities;

public class Recommendation
{
    public Guid Id { get; set; }
    public Guid AgentResultId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Priority Priority { get; set; }
    public string? Category { get; set; }

    public AgentResult AgentResult { get; set; } = null!;
}
