using EthiopianLegal.Domain.Entities;

namespace EthiopianLegal.Application.Interfaces;

/// <summary>
/// Stores user profiles. Implemented in Infrastructure with EF Core.
/// </summary>
public interface IUserProfileRepository
{
    /// <summary>Finds a profile by its auth user identifier.</summary>
    Task<UserProfile?> FindAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Adds a new profile to the store.</summary>
    Task AddAsync(UserProfile profile, CancellationToken cancellationToken = default);

    /// <summary>Returns one page of profiles.</summary>
    Task<(IReadOnlyList<UserProfile> Items, int TotalCount)> ListAsync(int skip, int take, CancellationToken cancellationToken = default);

    /// <summary>Saves pending changes.</summary>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
