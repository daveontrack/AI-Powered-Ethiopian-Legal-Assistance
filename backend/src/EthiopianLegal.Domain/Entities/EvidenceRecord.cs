using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Domain.Entities;

public sealed class EvidenceRecord : Entity
{
    private EvidenceRecord() { }
    private EvidenceRecord(Guid ownerId, string title, EvidenceType type, Guid? caseId)
    {
        OwnerId = ownerId;
        Title = title;
        EvidenceType = type;
        CaseId = caseId;
        Status = EvidenceStatus.Registered;
    }

    public Guid OwnerId { get; private set; }
    public Guid? CaseId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public EvidenceType EvidenceType { get; private set; }
    public EvidenceStatus Status { get; private set; }
    public EvidenceAccessLevel AccessLevel { get; private set; } = EvidenceAccessLevel.Read;
    public LegalCase? Case { get; private set; }
    public List<EvidenceFile> Files { get; private set; } = [];
    public List<EvidenceMetadata> Metadata { get; private set; } = [];
    public List<EvidencePermission> Permissions { get; private set; } = [];
    public List<EvidenceChainOfCustody> ChainOfCustody { get; private set; } = [];
    public List<EvidenceActivity> Activities { get; private set; } = [];

    public static EvidenceRecord Create(Guid ownerId, string title, EvidenceType type, Guid? caseId = null)
    {
        if (ownerId == Guid.Empty) throw new DomainException("Evidence needs an owner.");
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("An evidence title is required.");
        return new EvidenceRecord(ownerId, title.Trim(), type, caseId);
    }

    public void UpdateDetails(string? title, string? description)
    {
        if (title is not null)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new DomainException("An evidence title is required.");
            Title = title.Trim();
        }
        Description = description?.Trim();
    }

    public void ChangeStatus(EvidenceStatus status) => Status = status;

    public void AddMetadata(string key, string value, Guid actorId)
    {
        if (string.IsNullOrWhiteSpace(key)) throw new DomainException("A metadata key is required.");
        Metadata.Add(new EvidenceMetadata { EvidenceRecordId = Id, Key = key.Trim(), Value = value, AddedBy = actorId, AddedAt = DateTimeOffset.UtcNow });
    }

    public void GrantPermission(Guid userId, EvidenceAccessLevel level, Guid grantedBy)
    {
        if (userId == Guid.Empty) throw new DomainException("A user is required.");
        Permissions.Add(new EvidencePermission { EvidenceRecordId = Id, GrantedToUserId = userId, AccessLevel = level, GrantedBy = grantedBy, GrantedAt = DateTimeOffset.UtcNow });
    }
}
