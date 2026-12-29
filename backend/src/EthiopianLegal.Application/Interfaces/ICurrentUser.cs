namespace EthiopianLegal.Application.Interfaces;

/// <summary>
/// Describes the authenticated caller. The API implements it from the validated
/// Supabase access token; it never reads an identity from the request body.
/// </summary>
public interface ICurrentUser
{
    /// <summary>Gets the caller identifier, or <c>null</c> when the caller is anonymous.</summary>
    Guid? UserId { get; }

    /// <summary>Gets a value that indicates whether the caller is authenticated.</summary>
    bool IsAuthenticated { get; }

    /// <summary>Gets the email address from the token email claim.</summary>
    string? Email { get; }

    /// <summary>Gets the display name from the token claims, when one is present.</summary>
    string? DisplayName { get; }

    /// <summary>Gets the platform role from the <c>app_metadata</c> claim. Defaults to <c>public</c>.</summary>
    string Role { get; }
}
