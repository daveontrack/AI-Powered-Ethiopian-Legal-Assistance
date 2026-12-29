using System.Reflection;
using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Foundation endpoint that proves the API wiring. Business controllers start in Phase 02.
/// </summary>
[ApiController]
[Route(ApiRoutes.Base + "/system")]
[Tags("System")]
public sealed class SystemController(IHostEnvironment environment, IClock clock) : ControllerBase
{
    /// <summary>Returns API build and environment information.</summary>
    [HttpGet("info")]
    [Produces("application/json")]
    [ProducesResponseType<SystemInfoResponse>(StatusCodes.Status200OK)]
    public ActionResult<SystemInfoResponse> GetInfo()
    {
        var version = Assembly.GetExecutingAssembly().GetName().Version?.ToString();

        return Ok(new SystemInfoResponse(
            Name: "Ethiopian Legal Assistance API",
            Version: version,
            Environment: environment.EnvironmentName,
            ServerTimeUtc: clock.UtcNow));
    }
}
