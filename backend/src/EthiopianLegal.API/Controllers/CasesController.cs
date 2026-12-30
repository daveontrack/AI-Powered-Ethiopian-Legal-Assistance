using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Cases;
using EthiopianLegal.Application.Common.Models;
using EthiopianLegal.Application.Documents;
using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Case management endpoints for the signed-in lawyer.
/// </summary>
[ApiController]
[Authorize]
[Route(ApiRoutes.Base + "/cases")]
[Tags("Cases")]
public sealed class CasesController(CaseService caseService, DocumentService documentService) : ControllerBase
{
    /// <summary>Lists cases with optional filters and paging.</summary>
    [HttpGet]
    [Produces("application/json")]
    [ProducesResponseType<PagedResult<CaseResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedResult<CaseResponse>>> ListAsync(
        [FromQuery] string? search,
        [FromQuery] string? status,
        [FromQuery] string? jurisdiction,
        [FromQuery] int page,
        [FromQuery] int pageSize,
        CancellationToken cancellationToken)
    {
        var parsedStatus = ParseStatus(status);
        var parsedJurisdiction = ParseJurisdiction(jurisdiction);
        var pageRequest = new PageRequest
        {
            Page = page == 0 ? 1 : page,
            PageSize = pageSize == 0 ? PageRequest.DefaultPageSize : pageSize,
        };

        var result = await caseService.ListAsync(parsedStatus, parsedJurisdiction, search, pageRequest, cancellationToken);
        var response = new PagedResult<CaseResponse>(
            result.Items.Select(CaseResponse.From).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);

        return Ok(response);
    }

    /// <summary>Creates a case.</summary>
    [HttpPost]
    [Produces("application/json")]
    [ProducesResponseType<CaseResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CaseResponse>> CreateAsync(
        [FromBody] CreateCaseRequest request,
        CancellationToken cancellationToken)
    {
        var legalCase = await caseService.CreateAsync(
            new CreateCaseInput(
                request.Title,
                request.ClientName,
                request.Stage,
                request.Side,
                request.Jurisdiction,
                request.LegalAreas,
                request.OtherParties,
                request.Forum,
                request.CaseNumber,
                request.Description),
            cancellationToken);

        return Created($"{ApiRoutes.Base}/cases/{legalCase.Id}", CaseResponse.From(legalCase));
    }

    /// <summary>Returns one case.</summary>
    [HttpGet("{id:guid}")]
    [Produces("application/json")]
    [ProducesResponseType<CaseResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CaseResponse>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var legalCase = await caseService.GetAsync(id, cancellationToken);
        return Ok(CaseResponse.From(legalCase));
    }

    /// <summary>Updates a case.</summary>
    [HttpPut("{id:guid}")]
    [Produces("application/json")]
    [ProducesResponseType<CaseResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CaseResponse>> UpdateAsync(
        Guid id,
        [FromBody] UpdateCaseRequest request,
        CancellationToken cancellationToken)
    {
        var legalCase = await caseService.UpdateAsync(
            id,
            new UpdateCaseInput(
                request.Title,
                request.Stage,
                request.Status,
                request.OtherParties,
                request.Forum,
                request.CaseNumber,
                request.Description,
                request.LegalAreas),
            cancellationToken);

        return Ok(CaseResponse.From(legalCase));
    }

    /// <summary>Returns archived cases.</summary>
    [HttpGet("archived")]
    [Produces("application/json")]
    [ProducesResponseType<IReadOnlyList<CaseResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CaseResponse>>> ArchivedAsync(CancellationToken cancellationToken)
    {
        var items = await caseService.ListArchivedAsync(cancellationToken);
        return Ok(items.Select(CaseResponse.From).ToList());
    }

    /// <summary>Returns documents for a case.</summary>
    [HttpGet("{id:guid}/documents")]
    [Produces("application/json")]
    [ProducesResponseType<IReadOnlyList<DocumentResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DocumentResponse>>> DocumentsAsync(Guid id, CancellationToken cancellationToken)
    {
        var items = await documentService.ListByCaseAsync(id, cancellationToken);
        return Ok(items.Select(DocumentResponse.From).ToList());
    }

    /// <summary>Returns closed cases.</summary>
    [HttpGet("closed")]
    [Produces("application/json")]
    [ProducesResponseType<IReadOnlyList<CaseResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CaseResponse>>> ClosedAsync(CancellationToken cancellationToken)
    {
        var items = await caseService.ListClosedAsync(cancellationToken);
        return Ok(items.Select(CaseResponse.From).ToList());
    }

    private static CaseStatus? ParseStatus(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        if (Enum.TryParse<CaseStatus>(trimmed, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed))
        {
            return parsed;
        }

        try
        {
            return EnumText.Parse<CaseStatus>(trimmed);
        }
        catch (InvalidOperationException)
        {
            throw new ValidationException("status", "Unknown case status.");
        }
    }

    private static Jurisdiction? ParseJurisdiction(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        if (Enum.TryParse<Jurisdiction>(trimmed, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed))
        {
            return parsed;
        }

        try
        {
            return EnumText.Parse<Jurisdiction>(trimmed);
        }
        catch (InvalidOperationException)
        {
            throw new ValidationException("jurisdiction", "Unknown jurisdiction.");
        }
    }
}
