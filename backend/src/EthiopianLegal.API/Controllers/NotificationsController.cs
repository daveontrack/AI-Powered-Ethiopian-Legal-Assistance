using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Notifications;
using EthiopianLegal.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

[ApiController]
[Authorize]
[Route(ApiRoutes.Base + "/notifications")]
[Tags("Notifications")]
public sealed class NotificationsController(NotificationService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) => Ok(await service.ListAsync(ct));

    [HttpPost("{id:guid}/read")]
    public async Task<IActionResult> Read(Guid id, CancellationToken ct) { await service.MarkReadAsync(id, ct); return NoContent(); }

    [HttpGet("preferences")]
    public async Task<IActionResult> GetPreference(CancellationToken ct) => Ok(await service.GetPreferenceAsync(ct));

    [HttpPut("preferences")]
    public async Task<IActionResult> UpdatePreference([FromBody] UpdatePreferenceRequest request, CancellationToken ct)
    {
        await service.UpdatePreferenceAsync(request.Channel, request.IsEnabled, ct);
        return NoContent();
    }
}

public sealed record UpdatePreferenceRequest(NotificationChannel Channel, bool IsEnabled);
