using EthiopianLegal.Domain.Entities;

namespace EthiopianLegal.Application.Interfaces;

public interface IResearchRepository
{
    Task<ResearchProject?> FindProjectAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddProjectAsync(ResearchProject project, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ResearchProject>> ListProjectsByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task AddSessionAsync(ResearchSession session, CancellationToken cancellationToken = default);
    Task AddReferenceAsync(SavedReference reference, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SavedReference>> ListReferencesByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
