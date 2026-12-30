using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Appointments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

[ApiController]
[Authorize]
[Route(ApiRoutes.Base + "/appointments")]
[Tags("Appointments")]
public sealed class AppointmentsController(AppointmentService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) => Ok(await service.ListAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] RequestAppointmentRequest request, CancellationToken ct)
    {
        var appt = await service.RequestAsync(request.LawyerId, request.StartAt, request.EndAt, request.TimeZone, request.Reason, ct);
        return Created($"{ApiRoutes.Base}/appointments/{appt.Id}", appt);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) => Ok(await service.GetAsync(id, ct));

    [HttpPost("{id:guid}/accept")]
    public async Task<IActionResult> Accept(Guid id, CancellationToken ct) { await service.AcceptAsync(id, ct); return NoContent(); }

    [HttpPost("{id:guid}/reject")]
    public async Task<IActionResult> Reject(Guid id, CancellationToken ct) { await service.RejectAsync(id, ct); return NoContent(); }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelAppointmentRequest request, CancellationToken ct) { await service.CancelAsync(id, request.Reason, ct); return NoContent(); }

    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id, CancellationToken ct) { await service.CompleteAsync(id, ct); return NoContent(); }

    [HttpPost("{id:guid}/reschedule")]
    public async Task<IActionResult> Reschedule(Guid id, [FromBody] RescheduleAppointmentRequest request, CancellationToken ct) { await service.RescheduleAsync(id, request.StartAt, request.EndAt, request.TimeZone, ct); return NoContent(); }

    [HttpGet("availability")]
    public async Task<IActionResult> ListAvailability([FromQuery] Guid lawyerId, CancellationToken ct) => Ok(await service.ListAvailabilityAsync(lawyerId, ct));

    [HttpPost("availability")]
    public async Task<IActionResult> AddAvailability([FromBody] AddAvailabilityRequest request, CancellationToken ct)
    {
        await service.AddAvailabilityAsync(request.LawyerId, request.StartAt, request.EndAt, request.TimeZone, ct);
        return NoContent();
    }
}

public sealed record RequestAppointmentRequest(Guid LawyerId, DateTimeOffset StartAt, DateTimeOffset EndAt, string TimeZone, string? Reason);
public sealed record CancelAppointmentRequest(string Reason);
public sealed record RescheduleAppointmentRequest(DateTimeOffset StartAt, DateTimeOffset EndAt, string TimeZone);
public sealed record AddAvailabilityRequest(Guid LawyerId, DateTimeOffset StartAt, DateTimeOffset EndAt, string TimeZone);
