using EthiopianLegal.Domain.Common;

namespace EthiopianLegal.Domain.Entities;

public sealed class ResearchResult : Entity
{
    public Guid ResearchSessionId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Source { get; set; }
    public string? Citation { get; set; }
    public string? Snippet { get; set; }
    public double? Score { get; set; }
    public ResearchSession ResearchSession { get; set; } = null!;
}
