using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Domain.Entities;

public sealed class DraftDocument : Entity
{
    private DraftDocument() { }
    private DraftDocument(Guid ownerId, string title, DraftCategory category)
    {
        OwnerId = ownerId;
        Title = title;
        Category = category;
        Status = DraftStatus.Draft;
    }
    public Guid OwnerId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public DraftCategory Category { get; private set; }
    public DraftStatus Status { get; private set; }
    public Guid? CurrentVersionId { get; private set; }
    public List<DraftVersion> Versions { get; private set; } = [];
    public DraftVersion? CurrentVersion { get; private set; }

    public static DraftDocument Create(Guid ownerId, string title, DraftCategory category)
    {
        if (ownerId == Guid.Empty) throw new DomainException("A draft needs an owner.");
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("A draft title is required.");
        return new DraftDocument(ownerId, title.Trim(), category);
    }
    public void UpdateDetails(string? title, DraftCategory? category)
    {
        if (title is not null)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new DomainException("A draft title is required.");
            Title = title.Trim();
        }
        if (category is not null) Category = category.Value;
    }
    public void ChangeStatus(DraftStatus status) => Status = status;
    public void SetCurrentVersion(Guid versionId) => CurrentVersionId = versionId;
}
