using EthiopianLegal.Domain.Common;

namespace EthiopianLegal.Domain.Entities;

public sealed class SavedReference : Entity
{
    public Guid OwnerId { get; set; }
    public Guid? ResearchProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Citation { get; set; }
    public string? SourceUrl { get; set; }
    public string? Notes { get; set; }
    public ResearchProject? ResearchProject { get; set; }
}
