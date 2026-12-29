namespace EthiopianLegal.Domain.Enums;

/// <summary>
/// Lifecycle state of a user account.
/// </summary>
public enum UserAccountStatus
{
    /// <summary>The account can sign in.</summary>
    Active = 0,

    /// <summary>The account is blocked by an administrator and cannot sign in.</summary>
    Suspended = 1,

    /// <summary>The account is closed by the owner.</summary>
    Deactivated = 2,
}
