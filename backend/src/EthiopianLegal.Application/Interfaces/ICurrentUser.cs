namespace EthiopianLegal.Application.Interfaces;

/// <summary>
/// Describes the authenticated caller. Authentication is added in a later phase;
/// until then the default implementation reports an anonymous caller.
/// </summary>
public interface ICurrentUser
{
    /// <summary>Gets the caller identifier, or <c>null</c> when the caller is anonymous.</summary>
    Guid? UserId { get; }

    /// <summary>Gets a value that indicates whether the caller is authenticated.</summary>
    bool IsAuthenticated { get; }
}
