using EthiopianLegal.Application.Common.Models;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EthiopianLegal.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="ICaseRepository"/>.
/// </summary>
public sealed class CaseRepository(LegalAssistanceDbContext context) : ICaseRepository
{
    public async Task<LegalCase?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.LegalCases
            .Include(legalCase => legalCase.LegalAreas)
            .FirstOrDefaultAsync(legalCase => legalCase.Id == id, cancellationToken);

    public async Task AddAsync(LegalCase legalCase, CancellationToken cancellationToken = default) =>
        await context.LegalCases.AddAsync(legalCase, cancellationToken);

    public async Task<(IReadOnlyList<LegalCase> Items, int TotalCount)> ListAsync(
        Guid ownerProfileId,
        CaseStatus? status,
        Jurisdiction? jurisdiction,
        string? search,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        IQueryable<LegalCase> query = context.LegalCases
            .AsNoTracking()
            .Include(legalCase => legalCase.LegalAreas)
            .Where(legalCase => legalCase.OwnerProfileId == ownerProfileId);

        if (status is not null)
        {
            var value = status.Value;
            query = query.Where(legalCase => legalCase.Status == value);
        }

        if (jurisdiction is not null)
        {
            var value = jurisdiction.Value;
            query = query.Where(legalCase => legalCase.Jurisdiction == value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.ToLowerInvariant();
            query = query.Where(legalCase =>
                legalCase.Title.ToLower().Contains(term) ||
                (legalCase.Description != null && legalCase.Description.ToLower().Contains(term)) ||
                legalCase.ClientName.Value.ToLower().Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(legalCase => legalCase.UpdatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<LegalCase>> ListByStatusAsync(
        Guid ownerProfileId,
        CaseStatus status,
        CancellationToken cancellationToken = default) =>
        await context.LegalCases
            .AsNoTracking()
            .Include(legalCase => legalCase.LegalAreas)
            .Where(legalCase => legalCase.OwnerProfileId == ownerProfileId && legalCase.Status == status)
            .OrderByDescending(legalCase => legalCase.UpdatedAt)
            .ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}