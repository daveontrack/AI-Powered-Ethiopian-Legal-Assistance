using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Lawyers;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Lawyer endpoints for the authenticated user: submit a licence application and read
/// the current licence status. Licence review runs through the admin endpoints.
/// </summary>
[ApiController]
[Authorize]
[Route(ApiRoutes.Base + "/lawyers")]
[Tags("Lawyers")]
public sealed class LawyersController(LawyerLicenceService licenceService) : ControllerBase
{
    /// <summary>Submits a new licence application, or resubmits one that needs more information.</summary>
    [HttpPost("licence-application")]
    [Produces("application/json")]
    [ProducesResponseType<LawyerLicenceApplicationResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<LawyerLicenceApplicationResponse>> SubmitAsync(
        [FromBody] SubmitLicenceApplicationRequest request,
        CancellationToken cancellationToken)
    {
        var application = await licenceService.SubmitAsync(
            new SubmitLicenceApplicationInput(
                request.FullName,
                request.Email,
                request.PhoneNumber,
                request.LicenceNumber,
                request.LicenceType,
                request.ExpiryDate!.Value),
            cancellationToken);

        return Created(
            $"{ApiRoutes.Base}/lawyers/licence-status",
            LawyerLicenceApplicationResponse.From(application));
    }

    /// <summary>Returns the licence status and the latest application of the caller.</summary>
    [HttpGet("licence-status")]
    [Produces("application/json")]
    [ProducesResponseType<LicenceStatusResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LicenceStatusResponse>> GetStatusAsync(CancellationToken cancellationToken)
    {
        var application = await licenceService.GetOwnApplicationAsync(cancellationToken);

        return Ok(application is null
            ? new LicenceStatusResponse("not_submitted", null)
            : new LicenceStatusResponse(
                EnumText.ToStorage(application.Status),
                LawyerLicenceApplicationResponse.From(application)));
    }
}
