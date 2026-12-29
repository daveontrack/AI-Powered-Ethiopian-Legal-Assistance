using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.IntegrationTests.TestSupport;

/// <summary>
/// Test-only controller. It is registered through an application part in the test host
/// and is not part of the production API.
/// </summary>
[ApiController]
[Route("api/v1/test/validation")]
public sealed class ValidationProbeController : ControllerBase
{
    [HttpPost]
    public ActionResult<ValidationProbeRequest> Post([FromBody] ValidationProbeRequest request)
    {
        return Ok(request);
    }
}

/// <summary>Request with one required field.</summary>
public sealed class ValidationProbeRequest
{
    [Required]
    public string? Name { get; init; }
}
