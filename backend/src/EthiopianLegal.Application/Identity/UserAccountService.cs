using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Domain.ValueObjects;

namespace EthiopianLegal.Application.Identity;

/// <summary>
/// Connects the validated Supabase identity to the platform profile. The first call
/// creates the profile; later calls keep the stored role in line with the token role.
/// The account status is owned by the platform and is never taken from the token.
/// </summary>
public sealed class UserAccountService(
    ICurrentUser currentUser,
    IUserProfileRepository profiles,
    IAuditWriter auditTrail)
{
    /// <summary>Returns the caller profile, creating it on first use.</summary>
    public async Task<UserProfile> GetOrCreateProfileAsync(CancellationToken cancellationToken = default)
    {
        var userId = currentUser.UserId
            ?? throw new DomainException("The access token has no valid user identifier.");

        var tokenRole = ParseRole(currentUser.Role);
        var profile = await profiles.FindAsync(userId, cancellationToken);

        if (profile is not null)
        {
            var syncedRole = ResolveSyncedRole(profile.Role, tokenRole);
            if (profile.Role != syncedRole)
            {
                profile.ChangeRole(syncedRole);
                await profiles.SaveChangesAsync(cancellationToken);
                await RecordAsync("identity.role-synced", userId, new { role = syncedRole }, cancellationToken);
            }

            return profile;
        }

        if (string.IsNullOrWhiteSpace(currentUser.Email))
        {
            throw new DomainException("The access token has no email address.");
        }

        var email = EmailAddress.Create(currentUser.Email);
        var displayName = ResolveDisplayName(currentUser.DisplayName, email);

        var created = UserProfile.Register(userId, displayName, email, tokenRole);
        await profiles.AddAsync(created, cancellationToken);
        await profiles.SaveChangesAsync(cancellationToken);
        await RecordAsync("identity.profile-created", userId, new { role = tokenRole }, cancellationToken);

        return created;
    }

    /// <summary>Updates the display name and phone number of the caller profile.</summary>
    /// <param name="displayName">New display name, or <c>null</c> to keep the current one.</param>
    /// <param name="phoneNumber">New phone number, or <c>null</c> to keep the current one.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task<UserProfile> UpdateOwnProfileAsync(
        string? displayName,
        string? phoneNumber,
        CancellationToken cancellationToken = default)
    {
        var profile = await GetOrCreateProfileAsync(cancellationToken);

        if (displayName is not null)
        {
            profile.Rename(PersonName.Create(displayName));
        }

        if (phoneNumber is not null)
        {
            profile.UpdateContact(phoneNumber);
        }

        await profiles.SaveChangesAsync(cancellationToken);
        await RecordAsync("identity.profile-updated", profile.Id, null, cancellationToken);

        return profile;
    }

    private static PersonName ResolveDisplayName(string? tokenName, EmailAddress email)
    {
        var candidate = tokenName?.Trim();

        if (string.IsNullOrWhiteSpace(candidate))
        {
            var atIndex = email.Value.IndexOf('@', StringComparison.Ordinal);
            candidate = atIndex > 0 ? email.Value[..atIndex] : email.Value;
        }

        if (candidate.Length > PersonName.MaxLength)
        {
            candidate = candidate[..PersonName.MaxLength];
        }

        return PersonName.Create(candidate);
    }

    /// <summary>
    /// Admin roles belong to Supabase <c>app_metadata</c> and always follow the token,
    /// in both directions. The lawyer lifecycle belongs to the platform: a licence
    /// approval grants the lawyer role, and a submitted application keeps the pending
    /// role, even when the token still says <c>public</c> or <c>lawyer_pending</c>.
    /// </summary>
    private static UserRole ResolveSyncedRole(UserRole current, UserRole tokenRole)
    {
        if (tokenRole is UserRole.Admin or UserRole.SuperAdmin)
        {
            return tokenRole;
        }

        if (current is UserRole.Admin or UserRole.SuperAdmin)
        {
            return tokenRole;
        }

        if (tokenRole == UserRole.Lawyer)
        {
            return UserRole.Lawyer;
        }

        if (current == UserRole.Lawyer)
        {
            return UserRole.Lawyer;
        }

        if (current == UserRole.LawyerPending && tokenRole == UserRole.Public)
        {
            return UserRole.LawyerPending;
        }

        return tokenRole;
    }

    private static UserRole ParseRole(string? role) => role?.Trim().ToLowerInvariant() switch
    {
        "lawyer_pending" => UserRole.LawyerPending,
        "lawyer" => UserRole.Lawyer,
        "admin" => UserRole.Admin,
        "super_admin" => UserRole.SuperAdmin,
        _ => UserRole.Public,
    };

    private Task RecordAsync(string action, Guid resourceId, object? details, CancellationToken cancellationToken) =>
        auditTrail.RecordAsync(action, "user_profile", resourceId.ToString(), resourceId, details, cancellationToken);
}
