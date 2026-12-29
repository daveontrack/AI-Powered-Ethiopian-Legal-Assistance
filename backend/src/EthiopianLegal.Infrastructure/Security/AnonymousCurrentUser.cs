using EthiopianLegal.Application.Interfaces;

namespace EthiopianLegal.Infrastructure.Security;

/// <summary>
/// Placeholder caller until authentication is implemented. Always anonymous.
/// </summary>
public sealed class AnonymousCurrentUser : ICurrentUser
{
    public Guid? UserId => null;

    public bool IsAuthenticated => false;
}
