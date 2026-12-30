using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EthiopianLegal.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IDocumentRepository"/>.
/// </summary>
public sealed class DocumentRepository(LegalAssistanceDbContext context) : IDocumentRepository
{
    public async Task<CaseDocument?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.CaseDocuments.FindAsync([id], cancellationToken);

    public async Task AddAsync(CaseDocument document, CancellationToken cancellationToken = default) =>
        await context.CaseDocuments.AddAsync(document, cancellationToken);

    public async Task<IReadOnlyList<CaseDocument>> ListByCaseAsync(Guid caseId, CancellationToken cancellationToken = default) =>
        await context.CaseDocuments
            .AsNoTracking()
            .Where(document => document.CaseId == caseId)
            .OrderByDescending(document => document.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}