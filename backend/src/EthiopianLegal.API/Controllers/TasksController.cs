using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Tasks;
using EthiopianLegal.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

[ApiController]
[Authorize]
[Route(ApiRoutes.Base + "/tasks")]
[Tags("Tasks")]
public sealed class TasksController(TaskService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) => Ok(await service.ListAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request, CancellationToken ct)
    {
        var task = await service.CreateAsync(request.Title, request.Priority, request.DueAt, request.CaseId, request.Description, ct);
        return Created($"{ApiRoutes.Base}/tasks/{task.Id}", task);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) => Ok(await service.GetAsync(id, ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTaskRequest request, CancellationToken ct)
    {
        await service.UpdateAsync(id, request.Title, request.Description, request.Priority, request.DueAt, request.Status, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/assign")]
    public async Task<IActionResult> Assign(Guid id, [FromBody] AssignTaskRequest request, CancellationToken ct) { await service.AssignAsync(id, request.UserId, ct); return NoContent(); }

    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> Complete(Guid id, CancellationToken ct) { await service.CompleteAsync(id, ct); return NoContent(); }
}

public sealed record CreateTaskRequest(string Title, TaskPriority Priority, DateTimeOffset? DueAt, Guid? CaseId, string? Description);
public sealed record UpdateTaskRequest(string? Title, string? Description, TaskPriority? Priority, DateTimeOffset? DueAt, EthiopianLegal.Domain.Enums.TaskStatus? Status);
public sealed record AssignTaskRequest(Guid UserId);
