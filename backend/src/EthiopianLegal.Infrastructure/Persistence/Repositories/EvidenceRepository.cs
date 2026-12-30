using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EthiopianLegal.Infrastructure.Persistence.Repositories;

public sealed class EvidenceRepository(LegalAssistanceDbContext context) : IEvidenceRepository
{
    public async Task<EvidenceRecord?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.EvidenceRecords
            .Include(x => x.Files).Include(x => x.Metadata).Include(x => x.Permissions)
            .Include(x => x.ChainOfCustody).Include(x => x.Activities)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task AddAsync(EvidenceRecord record, CancellationToken cancellationToken = default) =>
        await context.EvidenceRecords.AddAsync(record, cancellationToken);

    public async Task<IReadOnlyList<EvidenceRecord>> ListByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default) =>
        await context.EvidenceRecords.AsNoTracking().Where(x => x.OwnerId == ownerId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);
}
