using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Research;
using EthiopianLegal.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

[ApiController]
[Authorize]
[Route(ApiRoutes.Base + "/research")]
[Tags("Research")]
public sealed class ResearchController(ResearchService service) : ControllerBase
{
    [HttpGet("projects")]
    public async Task<IActionResult> ListProjects(CancellationToken ct) => Ok(await service.ListProjectsAsync(ct));

    [HttpPost("projects")]
    public async Task<IActionResult> CreateProject([FromBody] CreateProjectRequest request, CancellationToken ct)
    {
        var project = await service.CreateProjectAsync(request.Title, request.Domain, request.Description, ct);
        return Created($"{ApiRoutes.Base}/research/projects/{project.Id}", project);
    }

    [HttpGet("projects/{id:guid}")]
    public async Task<IActionResult> GetProject(Guid id, CancellationToken ct) => Ok(await service.GetProjectAsync(id, ct));

    [HttpPost("sessions")]
    public async Task<IActionResult> StartSession([FromBody] StartSessionRequest request, CancellationToken ct) => Ok(await service.StartSessionAsync(request.ProjectId, ct));

    [HttpGet("references")]
    public async Task<IActionResult> ListReferences(CancellationToken ct) => Ok(await service.ListReferencesAsync(ct));

    [HttpPost("references")]
    public async Task<IActionResult> AddReference([FromBody] AddReferenceRequest request, CancellationToken ct)
    {
        await service.AddReferenceAsync(request.Title, request.Citation, request.SourceUrl, request.Notes, request.ProjectId, ct);
        return NoContent();
    }
}

public sealed record CreateProjectRequest(string Title, LegalDomain Domain, string? Description);
public sealed record StartSessionRequest(Guid? ProjectId);
public sealed record AddReferenceRequest(string Title, string? Citation, string? SourceUrl, string? Notes, Guid? ProjectId);
