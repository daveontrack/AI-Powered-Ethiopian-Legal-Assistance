using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Entities;
using Microsoft.EntityFrameworkCore;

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

    public async Task<(IReadOnlyList<UserProfile> Items, int TotalCount)> ListAsync(int skip, int take, CancellationToken cancellationToken = default)
    {
        var query = context.UserProfiles.AsNoTracking();
        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.OrderBy(profile => profile.Email.Value).Skip(skip).Take(take).ToListAsync(cancellationToken);
        return (items, totalCount);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
