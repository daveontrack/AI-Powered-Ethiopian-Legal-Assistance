using EthiopianLegal.Domain.Entities;

namespace EthiopianLegal.Application.Interfaces;

/// <summary>
/// Persistence contract for <see cref="CaseDocument"/> items.
/// </summary>
public interface IDocumentRepository
{
    Task<CaseDocument?> FindAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(CaseDocument document, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CaseDocument>> ListByCaseAsync(Guid caseId, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}