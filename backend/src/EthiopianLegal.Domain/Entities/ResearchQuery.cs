using EthiopianLegal.Domain.Common;

namespace EthiopianLegal.Domain.Entities;

public sealed class ResearchQuery : Entity
{
    public Guid ResearchProjectId { get; set; }
    public string QueryText { get; set; } = string.Empty;
    public string? Filters { get; set; }
    public ResearchProject ResearchProject { get; set; } = null!;
}
