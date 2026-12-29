using System.Security.Claims;
using EthiopianLegal.Application.Interfaces;

namespace EthiopianLegal.API.Authentication;

/// <summary>
/// Reads the caller identity from the validated Supabase token.
/// The API never reads a user id from a request body or query string.
/// </summary>
public sealed class HttpContextCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid? UserId
    {
        get
        {
            var subject = accessor.HttpContext?.User.FindFirstValue("sub")
                ?? accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(subject, out var userId) ? userId : null;
        }
    }

    public bool IsAuthenticated => accessor.HttpContext?.User.Identity?.IsAuthenticated == true;
}
