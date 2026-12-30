using EthiopianLegal.API.Authentication;
using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Admin;
using EthiopianLegal.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

[ApiController]
[Authorize(Policy = AuthorizationPolicies.Admin)]
[Route(ApiRoutes.Base + "/admin")]
[Tags("Admin")]
public sealed class AdminController(AdminService service) : ControllerBase
{
    [HttpGet("reports/summary")]
    public async Task<IActionResult> ReportSummary(CancellationToken ct) => Ok(await service.GetReportSummaryAsync(ct));

    [HttpGet("configurations")]
    public async Task<IActionResult> ListConfigs(CancellationToken ct) => Ok(await service.ListConfigsAsync(ct));

    [HttpPost("configurations")]
    public async Task<IActionResult> CreateConfig([FromBody] CreateConfigRequest request, CancellationToken ct)
    {
        var config = await service.CreateConfigAsync(request.Key, request.Category, request.Value, ct);
        return Created($"{ApiRoutes.Base}/admin/configurations/{config.Id}", config);
    }

    [HttpGet("configurations/{id:guid}")]
    public async Task<IActionResult> GetConfig(Guid id, CancellationToken ct) => Ok(await service.GetConfigAsync(id, ct));

    [HttpPut("configurations/{id:guid}")]
    public async Task<IActionResult> UpdateConfig(Guid id, [FromBody] UpdateConfigRequest request, CancellationToken ct) => Ok(await service.UpdateConfigAsync(id, request.Value, ct));

    [HttpPost("configurations/{id:guid}/activate")]
    public async Task<IActionResult> SetActive(Guid id, [FromBody] SetActiveRequest request, CancellationToken ct) { await service.SetActiveAsync(id, request.IsActive, ct); return NoContent(); }
}

public sealed record CreateConfigRequest(string Key, ConfigCategory Category, string Value);
public sealed record UpdateConfigRequest(string Value);
public sealed record SetActiveRequest(bool IsActive);
