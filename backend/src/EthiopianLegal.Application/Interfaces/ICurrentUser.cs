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
}
