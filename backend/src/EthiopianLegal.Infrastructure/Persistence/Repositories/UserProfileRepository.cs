using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Entities;

namespace EthiopianLegal.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IUserProfileRepository"/>.
/// </summary>
public sealed class UserProfileRepository(LegalAssistanceDbContext context) : IUserProfileRepository
{
    public async Task<UserProfile?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.UserProfiles.FindAsync([id], cancellationToken);

    public async Task AddAsync(UserProfile profile, CancellationToken cancellationToken = default) =>
        await context.UserProfiles.AddAsync(profile, cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
