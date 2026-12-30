using EthiopianLegal.API.Authentication;
using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Admin;
using EthiopianLegal.Application.Common.Models;
using EthiopianLegal.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Administration endpoints for user accounts.
/// </summary>
[ApiController]
[Authorize(Policy = AuthorizationPolicies.Admin)]
[Route(ApiRoutes.Base + "/admin/users")]
[Tags("Admin - Users")]
public sealed class AdminUsersController(AdminUserService userService) : ControllerBase
{
    /// <summary>Lists user profiles.</summary>
    [HttpGet]
    [Produces("application/json")]
    [ProducesResponseType<PagedResult<UserProfileResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<UserProfileResponse>>> ListAsync(
        [FromQuery] int page,
        [FromQuery] int pageSize,
        CancellationToken cancellationToken)
    {
        var pageRequest = new PageRequest
        {
            Page = page == 0 ? 1 : page,
            PageSize = pageSize == 0 ? PageRequest.DefaultPageSize : pageSize,
        };

        var result = await userService.ListAsync(pageRequest, cancellationToken);
        var response = new PagedResult<UserProfileResponse>(
            result.Items.Select(UserProfileResponse.From).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);

        return Ok(response);
    }

    /// <summary>Returns one user profile.</summary>
    [HttpGet("{id:guid}")]
    [Produces("application/json")]
    [ProducesResponseType<UserProfileResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserProfileResponse>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var profile = await userService.GetAsync(id, cancellationToken);
        return Ok(UserProfileResponse.From(profile));
    }

    /// <summary>Suspends a user.</summary>
    [HttpPost("{id:guid}/suspend")]
    [Produces("application/json")]
    [ProducesResponseType<UserProfileResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<UserProfileResponse>> SuspendAsync(
        Guid id,
        [FromBody] SuspendUserRequest request,
        CancellationToken cancellationToken)
    {
        var profile = await userService.SuspendAsync(id, request.Reason, cancellationToken);
        return Ok(UserProfileResponse.From(profile));
    }

    /// <summary>Reactivates a user.</summary>
    [HttpPost("{id:guid}/reactivate")]
    [Produces("application/json")]
    [ProducesResponseType<UserProfileResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<UserProfileResponse>> ReactivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var profile = await userService.ReactivateAsync(id, cancellationToken);
        return Ok(UserProfileResponse.From(profile));
    }
}

public sealed record SuspendUserRequest(string Reason);

public sealed record UserProfileResponse(
    Guid Id,
    string DisplayName,
    string Email,
    string? PhoneNumber,
    string Role,
    string Status,
    DateTimeOffset? SuspendedAt,
    string? SuspensionReason)
{
    public static UserProfileResponse From(UserProfile profile) =>
        new(
            profile.Id,
            profile.DisplayName.Value,
            profile.Email.Value,
            profile.PhoneNumber,
            profile.Role.ToString(),
            profile.Status.ToString(),
            profile.SuspendedAt,
            profile.SuspensionReason);
}
