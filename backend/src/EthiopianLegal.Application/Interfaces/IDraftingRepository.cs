using EthiopianLegal.Domain.Entities;

namespace EthiopianLegal.Application.Interfaces;

public interface IDraftingRepository
{
    Task<DraftDocument?> FindDocumentAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddDocumentAsync(DraftDocument document, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DraftDocument>> ListDocumentsByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task AddVersionAsync(DraftVersion version, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DraftTemplate>> ListTemplatesAsync(CancellationToken cancellationToken = default);
    Task AddTemplateAsync(DraftTemplate template, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
