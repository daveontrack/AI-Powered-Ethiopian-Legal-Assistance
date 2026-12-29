using System.Globalization;
using System.Security.Claims;
using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Identity;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Identity endpoints backed by Supabase Auth. Sign-in, sign-up and password reset
/// run on Supabase directly; the API validates the access token and keeps the
/// platform profile in sync.
/// </summary>
[ApiController]
[Authorize]
[Route(ApiRoutes.Base + "/auth")]
[Tags("Auth")]
public sealed class AuthController(UserAccountService accounts) : ControllerBase
{
    /// <summary>Returns the profile of the authenticated caller. Creates the profile on first use.</summary>
    [HttpGet("me")]
    [Produces("application/json")]
    [ProducesResponseType<AuthUserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthUserResponse>> GetMeAsync(CancellationToken cancellationToken)
    {
        var profile = await accounts.GetOrCreateProfileAsync(cancellationToken);
        return Ok(ToResponse(profile));
    }

    /// <summary>Updates the display name and phone number of the caller profile.</summary>
    [HttpPut("me")]
    [Produces("application/json")]
    [ProducesResponseType<AuthUserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthUserResponse>> UpdateMeAsync(
        [FromBody] UpdateOwnProfileRequest request,
        CancellationToken cancellationToken)
    {
        var profile = await accounts.UpdateOwnProfileAsync(request.DisplayName, request.PhoneNumber, cancellationToken);
        return Ok(ToResponse(profile));
    }

    private AuthUserResponse ToResponse(UserProfile profile)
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

        return new AuthUserResponse(
            Id: profile.Id,
            Email: profile.Email.Value,
            DisplayName: profile.DisplayName.Value,
            PhoneNumber: profile.PhoneNumber,
            Role: EnumText.ToStorage(profile.Role),
            Status: EnumText.ToStorage(profile.Status),
            ExpiresAtUtc: expiresAtUtc);
    }
}
