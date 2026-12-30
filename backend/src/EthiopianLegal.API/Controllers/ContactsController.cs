using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Contacts;
using EthiopianLegal.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

[ApiController]
[Authorize]
[Route(ApiRoutes.Base + "/contacts")]
[Tags("Contacts")]
public sealed class ContactsController(ContactService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct) => Ok(await service.ListAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateContactRequest request, CancellationToken ct)
    {
        var contact = await service.CreateAsync(request.Name, request.Type, request.Category, request.Email, request.Phone, request.Organization, request.Notes, ct);
        return Created($"{ApiRoutes.Base}/contacts/{contact.Id}", contact);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) => Ok(await service.GetAsync(id, ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateContactRequest request, CancellationToken ct)
    {
        await service.UpdateAsync(id, request.Name, request.Type, request.Category, request.Email, request.Phone, request.Organization, request.Notes, ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/notes")]
    public async Task<IActionResult> AddNote(Guid id, [FromBody] AddNoteRequest request, CancellationToken ct)
    {
        await service.AddNoteAsync(id, request.Text, ct);
        return NoContent();
    }
}

public sealed record CreateContactRequest(string Name, ContactType Type, ContactCategory Category, string? Email, string? Phone, string? Organization, string? Notes);
public sealed record UpdateContactRequest(string? Name, ContactType? Type, ContactCategory? Category, string? Email, string? Phone, string? Organization, string? Notes);
public sealed record AddNoteRequest(string Text);
