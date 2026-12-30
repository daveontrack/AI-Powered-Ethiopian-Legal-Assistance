using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Drafting;
using EthiopianLegal.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

[ApiController]
[Authorize]
[Route(ApiRoutes.Base + "/drafting")]
[Tags("Drafting")]
public sealed class DraftingController(DraftingService service) : ControllerBase
{
    [HttpGet("documents")]
    public async Task<IActionResult> ListDocuments(CancellationToken ct) => Ok(await service.ListAsync(ct));

    [HttpPost("documents")]
    public async Task<IActionResult> CreateDocument([FromBody] CreateDraftRequest request, CancellationToken ct)
    {
        var doc = await service.CreateAsync(request.Title, request.Category, ct);
        return Created($"{ApiRoutes.Base}/drafting/documents/{doc.Id}", doc);
    }

    [HttpGet("documents/{id:guid}")]
    public async Task<IActionResult> GetDocument(Guid id, CancellationToken ct) => Ok(await service.GetAsync(id, ct));

    [HttpPost("documents/{id:guid}/versions")]
    public async Task<IActionResult> AddVersion(Guid id, [FromBody] AddVersionRequest request, CancellationToken ct) => Ok(await service.AddVersionAsync(id, request.Content, request.ChangeNote, ct));

    [HttpGet("templates")]
    public async Task<IActionResult> ListTemplates(CancellationToken ct) => Ok(await service.ListTemplatesAsync(ct));

    [HttpPost("templates")]
    public async Task<IActionResult> CreateTemplate([FromBody] CreateTemplateRequest request, CancellationToken ct) => Ok(await service.CreateTemplateAsync(request.Name, request.Category, request.Content, request.LanguageCode, ct));
}

public sealed record CreateDraftRequest(string Title, DraftCategory Category);
public sealed record AddVersionRequest(string Content, string? ChangeNote);
public sealed record CreateTemplateRequest(string Name, DraftCategory Category, string Content, string LanguageCode = "en");
