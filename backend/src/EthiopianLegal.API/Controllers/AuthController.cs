using System.Globalization;
using System.Security.Claims;
using EthiopianLegal.API.Authentication;
using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Identity endpoints backed by Supabase Auth. Sign-in, sign-up and password reset
/// run on Supabase directly; the API validates the resulting access tokens.
/// </summary>
[ApiController]
[Authorize]
[Route(ApiRoutes.Base + "/auth")]
[Tags("Auth")]
public sealed class AuthController(ICurrentUser currentUser) : ControllerBase
{
    /// <summary>Returns the identity of the authenticated caller.</summary>
    [HttpGet("me")]
    [Produces("application/json")]
    [ProducesResponseType<AuthUserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<AuthUserResponse> GetMe()
    {
        DateTimeOffset? expiresAtUtc = null;
        if (long.TryParse(
                User.FindFirstValue("exp"),
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var expiresInSeconds))
        {
            expiresAtUtc = DateTimeOffset.FromUnixTimeSeconds(expiresInSeconds);
        }

        return Ok(new AuthUserResponse(
            Id: currentUser.UserId,
            Email: User.FindFirstValue("email"),
            Role: User.FindFirstValue(SupabaseClaimsTransformation.RoleClaimType)
                ?? SupabaseClaimsTransformation.DefaultRole,
            ExpiresAtUtc: expiresAtUtc));
    }
}
