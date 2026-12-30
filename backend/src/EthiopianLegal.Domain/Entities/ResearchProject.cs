using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Domain.Entities;

public sealed class ResearchProject : Entity
{
    private ResearchProject() { }
    private ResearchProject(Guid ownerId, string title, LegalDomain domain)
    {
        OwnerId = ownerId;
        Title = title;
        LegalDomain = domain;
        Status = ResearchStatus.Draft;
    }
    public Guid OwnerId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public LegalDomain LegalDomain { get; private set; }
    public ResearchStatus Status { get; private set; }
    public List<ResearchQuery> Queries { get; private set; } = [];
    public List<ResearchSession> Sessions { get; private set; } = [];
    public List<SavedReference> SavedReferences { get; private set; } = [];

    public static ResearchProject Create(Guid ownerId, string title, LegalDomain domain)
    {
        if (ownerId == Guid.Empty) throw new DomainException("A research project needs an owner.");
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("A research title is required.");
        return new ResearchProject(ownerId, title.Trim(), domain);
    }
    public void UpdateDetails(string? title, string? description, LegalDomain? domain)
    {
        if (title is not null)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new DomainException("A research title is required.");
            Title = title.Trim();
        }
        Description = description?.Trim();
        if (domain is not null) LegalDomain = domain.Value;
    }
    public void ChangeStatus(ResearchStatus status) => Status = status;
}
