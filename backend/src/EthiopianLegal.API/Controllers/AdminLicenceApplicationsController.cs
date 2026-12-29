using EthiopianLegal.API.Authentication;
using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Common.Models;
using EthiopianLegal.Application.Lawyers;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Administration endpoints for lawyer licence verification. All routes need the
/// <see cref="AuthorizationPolicies.Admin"/> policy.
/// </summary>
[ApiController]
[Authorize(Policy = AuthorizationPolicies.Admin)]
[Route(ApiRoutes.Base + "/admin/licence-applications")]
[Tags("Admin - Lawyer licence verification")]
public sealed class AdminLicenceApplicationsController(LawyerLicenceService licenceService) : ControllerBase
{
    /// <summary>Lists applications, newest first, with optional status filter and paging.</summary>
    [HttpGet]
    [Produces("application/json")]
    [ProducesResponseType<PagedResult<LawyerLicenceApplicationResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResult<LawyerLicenceApplicationResponse>>> ListAsync(
        [FromQuery] string? status,
        [FromQuery] int page,
        [FromQuery] int pageSize,
        CancellationToken cancellationToken)
    {
        var parsedStatus = ParseStatus(status);
        var pageRequest = new PageRequest
        {
            Page = page == 0 ? 1 : page,
            PageSize = pageSize == 0 ? PageRequest.DefaultPageSize : pageSize,
        };

        var result = await licenceService.ListAsync(parsedStatus, pageRequest, cancellationToken);
        var response = new PagedResult<LawyerLicenceApplicationResponse>(
            result.Items.Select(LawyerLicenceApplicationResponse.From).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);

        return Ok(response);
    }

    /// <summary>Returns one application.</summary>
    [HttpGet("{id:guid}")]
    [Produces("application/json")]
    [ProducesResponseType<LawyerLicenceApplicationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LawyerLicenceApplicationResponse>> GetAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var application = await licenceService.GetAsync(id, cancellationToken);
        return Ok(LawyerLicenceApplicationResponse.From(application));
    }

    /// <summary>Approves a submitted or under-review application and promotes the applicant to lawyer.</summary>
    [HttpPost("{id:guid}/approve")]
    [Produces("application/json")]
    [ProducesResponseType<LawyerLicenceApplicationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LawyerLicenceApplicationResponse>> ApproveAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var application = await licenceService.ApproveAsync(id, cancellationToken);
        return Ok(LawyerLicenceApplicationResponse.From(application));
    }

    /// <summary>Rejects a submitted or under-review application.</summary>
    [HttpPost("{id:guid}/reject")]
    [Produces("application/json")]
    [ProducesResponseType<LawyerLicenceApplicationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<LawyerLicenceApplicationResponse>> RejectAsync(
        Guid id,
        [FromBody] RejectLicenceApplicationRequest request,
        CancellationToken cancellationToken)
    {
        var application = await licenceService.RejectAsync(id, request.Reason, cancellationToken);
        return Ok(LawyerLicenceApplicationResponse.From(application));
    }

    /// <summary>Asks the applicant for more information.</summary>
    [HttpPost("{id:guid}/request-info")]
    [Produces("application/json")]
    [ProducesResponseType<LawyerLicenceApplicationResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<LawyerLicenceApplicationResponse>> RequestInfoAsync(
        Guid id,
        [FromBody] RequestLicenceInfoRequest request,
        CancellationToken cancellationToken)
    {
        var application = await licenceService.RequestMoreInformationAsync(id, request.Note, cancellationToken);
        return Ok(LawyerLicenceApplicationResponse.From(application));
    }

    private static LawyerVerificationStatus? ParseStatus(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();

        if (char.IsDigit(trimmed[0]))
        {
            throw new ValidationException("status", "Unknown licence application status.");
        }

        if (Enum.TryParse<LawyerVerificationStatus>(trimmed, ignoreCase: true, out var parsed) &&
            Enum.IsDefined(parsed))
        {
            return parsed;
        }

        try
        {
            return EnumText.Parse<LawyerVerificationStatus>(trimmed);
        }
        catch (InvalidOperationException)
        {
            throw new ValidationException("status", "Unknown licence application status.");
        }
    }
}
