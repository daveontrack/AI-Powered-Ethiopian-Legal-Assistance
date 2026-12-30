using EthiopianLegal.Domain.Common;

namespace EthiopianLegal.Domain.Entities;

public sealed class ResearchSession : Entity
{
    public Guid? ResearchProjectId { get; set; }
    public Guid OwnerId { get; set; }
    public DateTimeOffset StartedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? EndedAt { get; set; }
    public List<ResearchResult> Results { get; set; } = [];
    public ResearchProject? ResearchProject { get; set; }
}
