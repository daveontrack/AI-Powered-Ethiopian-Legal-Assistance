using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Domain.ValueObjects;

namespace EthiopianLegal.Domain.Entities;

/// <summary>
/// Profile of a signed-in user. The identifier is the Supabase Auth user id.
/// </summary>
public sealed class UserProfile : Entity
{
    // Used by EF Core when the row is materialised.
    private UserProfile()
    {
    }

    private UserProfile(Guid id, PersonName displayName, EmailAddress email, UserRole role)
    {
        Id = id;
        DisplayName = displayName;
        Email = email;
        Role = role;
        Status = UserAccountStatus.Active;
    }

    /// <summary>Gets the display name.</summary>
    public PersonName DisplayName { get; private set; } = null!;

    /// <summary>Gets the email address. Unique across profiles.</summary>
    public EmailAddress Email { get; private set; } = null!;

    /// <summary>Gets the optional phone number.</summary>
    public string? PhoneNumber { get; private set; }

    /// <summary>Gets the account role.</summary>
    public UserRole Role { get; private set; }

    /// <summary>Gets the account status.</summary>
    public UserAccountStatus Status { get; private set; }

    /// <summary>Gets when the account was suspended.</summary>
    public DateTimeOffset? SuspendedAt { get; private set; }

    /// <summary>Gets the reason for the suspension.</summary>
    public string? SuspensionReason { get; private set; }

    /// <summary>Gets the licence applications of the user.</summary>
    public List<LawyerLicenceApplication> LicenceApplications { get; private set; } = [];

    /// <summary>Gets the cases owned by the user.</summary>
    public List<LegalCase> Cases { get; private set; } = [];

    /// <summary>Creates a profile for a new user.</summary>
    public static UserProfile Register(Guid id, PersonName displayName, EmailAddress email, UserRole role)
    {
        ArgumentNullException.ThrowIfNull(displayName);
        ArgumentNullException.ThrowIfNull(email);

        if (id == Guid.Empty)
        {
            throw new DomainException("A user profile needs the auth user identifier.");
        }

        return new UserProfile(id, displayName, email, role);
    }

    /// <summary>Changes the display name.</summary>
    public void Rename(PersonName displayName)
    {
        ArgumentNullException.ThrowIfNull(displayName);
        DisplayName = displayName;
    }

    /// <summary>Changes the optional phone number.</summary>
    public void UpdateContact(string? phoneNumber)
    {
        var trimmed = phoneNumber?.Trim();
        if (trimmed is { Length: > 32 })
        {
            throw new DomainException("A phone number cannot be longer than 32 characters.");
        }

        PhoneNumber = string.IsNullOrWhiteSpace(trimmed) ? null : trimmed;
    }

    /// <summary>Changes the role.</summary>
    public void ChangeRole(UserRole role) => Role = role;

    /// <summary>Suspends the account.</summary>
    public void Suspend(DateTimeOffset at, string reason)
    {
        if (Status == UserAccountStatus.Deactivated)
        {
            throw new DomainException("A deactivated account cannot be suspended.");
        }

        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainException("A suspension reason is required.");
        }

        Status = UserAccountStatus.Suspended;
        SuspendedAt = at;
        SuspensionReason = reason.Trim();
    }

    /// <summary>Reactivates a suspended account.</summary>
    public void Reactivate()
    {
        Status = UserAccountStatus.Active;
        SuspendedAt = null;
        SuspensionReason = null;
    }
}
