using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.IntegrationTests.TestSupport;

/// <summary>
/// Test-only protected endpoint. Registered through an application part in the test host
/// and not part of the production API.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/test/protected")]
public sealed class ProtectedProbeController : ControllerBase
{
    [HttpGet]
    public ActionResult<object> Get() => Ok(new { ok = true });
}
