using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Application.Evidence;

public sealed class EvidenceService(ICurrentUser currentUser, IEvidenceRepository repo, IAuditWriter audit, IClock clock)
{
    private Guid RequireOwner() => currentUser.UserId ?? throw new DomainException("No user id.");
    public async Task<EvidenceRecord> CreateAsync(string title, EvidenceType type, Guid? caseId, string? description, CancellationToken ct = default)
    {
        var ownerId = RequireOwner();
        var record = EvidenceRecord.Create(ownerId, title, type, caseId);
        record.UpdateDetails(title, description);
        await repo.AddAsync(record, ct);
        await repo.SaveChangesAsync(ct);
        await audit.RecordAsync("evidence.created", "evidence_record", record.Id.ToString(), currentUser.UserId, null, ct);
        return record;
    }
    public async Task<EvidenceRecord> GetAsync(Guid id, CancellationToken ct = default)
    {
        var record = await repo.FindAsync(id, ct) ?? throw new NotFoundException("Evidence", id);
        if (record.OwnerId != RequireOwner()) throw new NotFoundException("Evidence", id);
        return record;
    }
    public async Task<IReadOnlyList<EvidenceRecord>> ListAsync(CancellationToken ct = default) => await repo.ListByOwnerAsync(RequireOwner(), ct);
    public async Task AddFileAsync(Guid id, string fileName, string contentType, long sizeBytes, string storageKey, string checksum, CancellationToken ct = default)
    {
        var record = await GetAsync(id, ct);
        record.Files.Add(new EvidenceFile { EvidenceRecordId = id, FileName = fileName, ContentType = contentType, SizeBytes = sizeBytes, StorageKey = storageKey, ChecksumSha256 = checksum, UploadedBy = currentUser.UserId, UploadedAt = clock.UtcNow });
        await repo.SaveChangesAsync(ct);
    }
    public async Task AddMetadataAsync(Guid id, string key, string value, CancellationToken ct = default)
    {
        var record = await GetAsync(id, ct);
        record.AddMetadata(key, value, RequireOwner());
        await repo.SaveChangesAsync(ct);
    }
    public async Task AddChainOfCustodyAsync(Guid id, string action, string? location, string? notes, CancellationToken ct = default)
    {
        var record = await GetAsync(id, ct);
        record.ChainOfCustody.Add(new EvidenceChainOfCustody { EvidenceRecordId = id, ActorId = currentUser.UserId, Action = action, Location = location, Notes = notes, OccurredAt = clock.UtcNow });
        await repo.SaveChangesAsync(ct);
    }
    public async Task AddActivityAsync(Guid id, string action, string? details, CancellationToken ct = default)
    {
        var record = await GetAsync(id, ct);
        record.Activities.Add(new EvidenceActivity { EvidenceRecordId = id, ActorId = currentUser.UserId, Action = action, Details = details, OccurredAt = clock.UtcNow });
        await repo.SaveChangesAsync(ct);
    }
    public async Task ChangeStatusAsync(Guid id, EvidenceStatus status, CancellationToken ct = default)
    {
        var record = await GetAsync(id, ct);
        record.ChangeStatus(status);
        await repo.SaveChangesAsync(ct);
    }
}
