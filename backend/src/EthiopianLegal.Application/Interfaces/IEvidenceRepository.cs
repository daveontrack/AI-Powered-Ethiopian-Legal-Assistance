using EthiopianLegal.Domain.Entities;

namespace EthiopianLegal.Application.Interfaces;

public interface IEvidenceRepository
{
    Task<EvidenceRecord?> FindAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(EvidenceRecord record, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EvidenceRecord>> ListByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
