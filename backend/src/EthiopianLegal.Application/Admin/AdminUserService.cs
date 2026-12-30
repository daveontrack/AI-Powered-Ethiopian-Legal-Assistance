using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Common.Models;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;

namespace EthiopianLegal.Application.Admin;

/// <summary>
/// Administration of user accounts.
/// </summary>
public sealed class AdminUserService(
    IUserProfileRepository users,
    IAuditWriter auditTrail,
    IClock clock,
    ICurrentUser currentUser)
{
    /// <summary>Returns one user profile.</summary>
    public async Task<UserProfile> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await users.FindAsync(id, cancellationToken) ?? throw new NotFoundException("User profile", id);

    /// <summary>Returns one page of user profiles.</summary>
    public async Task<PagedResult<UserProfile>> ListAsync(PageRequest pageRequest, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(pageRequest);
        var (page, pageSize) = pageRequest.Normalize();
        var (items, totalCount) = await users.ListAsync((page - 1) * pageSize, pageSize, cancellationToken);
        return new PagedResult<UserProfile>(items, page, pageSize, totalCount);
    }

    /// <summary>Suspends a user account.</summary>
    public async Task<UserProfile> SuspendAsync(Guid id, string reason, CancellationToken cancellationToken = default)
    {
        var profile = await users.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException("User profile", id);

        profile.Suspend(clock.UtcNow, reason);
        await users.SaveChangesAsync(cancellationToken);
        await auditTrail.RecordAsync(
            "user.suspended",
            "user_profile",
            profile.Id.ToString(),
            currentUser.UserId,
            new { reason },
            cancellationToken);
        return profile;
    }

    /// <summary>Reactivates a suspended user account.</summary>
    public async Task<UserProfile> ReactivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var profile = await users.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException("User profile", id);

        profile.Reactivate();
        await users.SaveChangesAsync(cancellationToken);
        await auditTrail.RecordAsync(
            "user.reactivated",
            "user_profile",
            profile.Id.ToString(),
            currentUser.UserId,
            null,
            cancellationToken);
        return profile;
    }
}
