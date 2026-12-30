using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Application.Drafting;

public sealed class DraftingService(ICurrentUser currentUser, IDraftingRepository repo, IAuditWriter audit, IClock clock)
{
    private Guid RequireOwner() => currentUser.UserId ?? throw new DomainException("No user id.");
    public async Task<DraftDocument> CreateAsync(string title, DraftCategory category, CancellationToken ct = default)
    {
        var ownerId = RequireOwner();
        var doc = DraftDocument.Create(ownerId, title, category);
        await repo.AddDocumentAsync(doc, ct);
        await repo.SaveChangesAsync(ct);
        await audit.RecordAsync("draft.created", "draft_document", doc.Id.ToString(), currentUser.UserId, null, ct);
        return doc;
    }
    public async Task<IReadOnlyList<DraftDocument>> ListAsync(CancellationToken ct = default) => await repo.ListDocumentsByOwnerAsync(RequireOwner(), ct);
    public async Task<DraftDocument> GetAsync(Guid id, CancellationToken ct = default)
    {
        var doc = await repo.FindDocumentAsync(id, ct) ?? throw new NotFoundException("Draft", id);
        if (doc.OwnerId != RequireOwner()) throw new NotFoundException("Draft", id);
        return doc;
    }
    public async Task<DraftVersion> AddVersionAsync(Guid documentId, string content, string? changeNote, CancellationToken ct = default)
    {
        var doc = await GetAsync(documentId, ct);
        var next = doc.Versions.Count + 1;
        var version = new DraftVersion { DraftDocumentId = documentId, VersionNumber = next, Content = content, ChangeNote = changeNote, CreatedBy = currentUser.UserId, CreatedAt = clock.UtcNow };
        await repo.AddVersionAsync(version, ct);
        doc.SetCurrentVersion(version.Id);
        await repo.SaveChangesAsync(ct);
        return version;
    }
    public async Task<IReadOnlyList<DraftTemplate>> ListTemplatesAsync(CancellationToken ct = default) => await repo.ListTemplatesAsync(ct);
    public async Task<DraftTemplate> CreateTemplateAsync(string name, DraftCategory category, string content, string languageCode, CancellationToken ct = default)
    {
        var template = DraftTemplate.Create(name, category, content, languageCode);
        await repo.AddTemplateAsync(template, ct);
        await repo.SaveChangesAsync(ct);
        return template;
    }
}
