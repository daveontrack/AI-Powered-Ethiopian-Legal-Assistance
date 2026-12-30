using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Common.Models;
using EthiopianLegal.Application.Documents;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Case document endpoints.
/// </summary>
[ApiController]
[Authorize]
[Route(ApiRoutes.Base + "/documents")]
[Tags("Documents")]
public sealed class DocumentsController(DocumentService documentService) : ControllerBase
{
    /// <summary>Creates a document metadata record.</summary>
    [HttpPost]
    [Produces("application/json")]
    [ProducesResponseType<DocumentResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentResponse>> CreateAsync(
        [FromBody] CreateDocumentRequest request,
        CancellationToken cancellationToken)
    {
        var document = await documentService.CreateAsync(
            request.CaseId,
            request.FileName,
            request.ContentType,
            request.SizeBytes,
            request.StorageKey,
            cancellationToken);

        return Created($"{ApiRoutes.Base}/documents/{document.Id}", DocumentResponse.From(document));
    }

    /// <summary>Returns one document.</summary>
    [HttpGet("{id:guid}")]
    [Produces("application/json")]
    [ProducesResponseType<DocumentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DocumentResponse>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var document = await documentService.GetAsync(id, cancellationToken);
        return Ok(DocumentResponse.From(document));
    }
}
