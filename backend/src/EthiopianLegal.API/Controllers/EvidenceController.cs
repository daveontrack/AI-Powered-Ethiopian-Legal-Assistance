using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Evidence;
using EthiopianLegal.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

[ApiController]
[Authorize]
[Route(ApiRoutes.Base + "/evidence")]
[Tags("Evidence")]
public sealed class EvidenceController(EvidenceService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) => Ok(await service.ListAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) => Ok(await service.GetAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateEvidenceRequest request, CancellationToken ct)
    {
        var record = await service.CreateAsync(request.Title, request.Type, request.CaseId, request.Description, ct);
        return Created($"{ApiRoutes.Base}/evidence/{record.Id}", record);
    }

    [HttpPost("{id:guid}/files")]
    public async Task<IActionResult> AddFile(Guid id, [FromBody] AddEvidenceFileRequest request, CancellationToken ct)
    {
        await service.AddFileAsync(id, request.FileName, request.ContentType, request.SizeBytes, request.StorageKey, request.ChecksumSha256, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/metadata")]
    public async Task<IActionResult> AddMetadata(Guid id, [FromBody] AddMetadataRequest request, CancellationToken ct)
    {
        await service.AddMetadataAsync(id, request.Key, request.Value, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/chain-of-custody")]
    public async Task<IActionResult> AddChain(Guid id, [FromBody] AddChainRequest request, CancellationToken ct)
    {
        await service.AddChainOfCustodyAsync(id, request.Action, request.Location, request.Notes, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/activity")]
    public async Task<IActionResult> AddActivity(Guid id, [FromBody] AddActivityRequest request, CancellationToken ct)
    {
        await service.AddActivityAsync(id, request.Action, request.Details, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangeStatusRequest request, CancellationToken ct)
    {
        await service.ChangeStatusAsync(id, request.Status, ct);
        return NoContent();
    }
}

public sealed record CreateEvidenceRequest(string Title, EvidenceType Type, Guid? CaseId, string? Description);
public sealed record AddEvidenceFileRequest(string FileName, string ContentType, long SizeBytes, string StorageKey, string ChecksumSha256);
public sealed record AddMetadataRequest(string Key, string Value);
public sealed record AddChainRequest(string Action, string? Location, string? Notes);
public sealed record AddActivityRequest(string Action, string? Details);
public sealed record ChangeStatusRequest(EvidenceStatus Status);
