using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Domain.Entities;

public sealed class EvidencePermission : Entity
{
    public Guid EvidenceRecordId { get; set; }
    public Guid GrantedToUserId { get; set; }
    public EvidenceAccessLevel AccessLevel { get; set; }
    public Guid? GrantedBy { get; set; }
    public DateTimeOffset GrantedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? RevokedAt { get; set; }
    public EvidenceRecord EvidenceRecord { get; set; } = null!;
}
