using EthiopianLegal.Application.Common.Models;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Application.Interfaces;

/// <summary>
/// Persistence contract for <see cref="LegalCase"/> items.
/// </summary>
public interface ICaseRepository
{
    Task<LegalCase?> FindAsync(Guid id, CancellationToken cancellationToken = default);

    Task AddAsync(LegalCase legalCase, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<LegalCase> Items, int TotalCount)> ListAsync(
        Guid ownerProfileId,
        CaseStatus? status,
        Jurisdiction? jurisdiction,
        string? search,
        int skip,
        int take,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<LegalCase>> ListByStatusAsync(
        Guid ownerProfileId,
        CaseStatus status,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}