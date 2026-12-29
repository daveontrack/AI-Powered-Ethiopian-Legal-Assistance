using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Common.Models;
using EthiopianLegal.Application.Library;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Public read access to the legal library. Only published sources are visible, and
/// research search returns articles of published and indexed sources.
/// </summary>
[ApiController]
[AllowAnonymous]
[Route(ApiRoutes.Base + "/library")]
[Tags("Legal library")]
public sealed class LibraryController(LegalLibraryService library) : ControllerBase
{
    /// <summary>Lists published legal sources with optional filters and paging.</summary>
    [HttpGet("sources")]
    [Produces("application/json")]
    [ProducesResponseType<PagedResult<LegalSourceSummaryResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PagedResult<LegalSourceSummaryResponse>>> ListSourcesAsync(
        [FromQuery] string? jurisdiction,
        [FromQuery] string? type,
        [FromQuery] string? language,
        [FromQuery] string? search,
        [FromQuery] int page,
        [FromQuery] int pageSize,
        CancellationToken cancellationToken)
    {
        var result = await library.ListPublishedAsync(
            QueryEnums.ParseOptional<Jurisdiction>(jurisdiction, "jurisdiction"),
            QueryEnums.ParseOptional<LegalSourceType>(type, "type"),
            language,
            search,
            CreatePageRequest(page, pageSize),
            cancellationToken);

        var response = new PagedResult<LegalSourceSummaryResponse>(
            result.Items.Select(LegalSourceSummaryResponse.From).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);

        return Ok(response);
    }

    /// <summary>Returns one published source with versions and articles.</summary>
    [HttpGet("sources/{id:guid}")]
    [Produces("application/json")]
    [ProducesResponseType<LegalSourceDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LegalSourceDetailResponse>> GetSourceAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var source = await library.GetPublishedSourceAsync(id, cancellationToken);
        return Ok(LegalSourceDetailResponse.From(source));
    }

    /// <summary>Searches articles of published and indexed sources.</summary>
    [HttpGet("search")]
    [Produces("application/json")]
    [ProducesResponseType<PagedResult<LegalSearchResultResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<PagedResult<LegalSearchResultResponse>>> SearchAsync(
        [FromQuery] string? q,
        [FromQuery] string? jurisdiction,
        [FromQuery] int page,
        [FromQuery] int pageSize,
        CancellationToken cancellationToken)
    {
        var result = await library.SearchAsync(
            q ?? string.Empty,
            QueryEnums.ParseOptional<Jurisdiction>(jurisdiction, "jurisdiction"),
            CreatePageRequest(page, pageSize),
            cancellationToken);

        var response = new PagedResult<LegalSearchResultResponse>(
            result.Items.Select(LegalSearchResultResponse.From).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);

        return Ok(response);
    }

    private static PageRequest CreatePageRequest(int page, int pageSize) =>
        new()
        {
            Page = page <= 0 ? 1 : page,
            PageSize = pageSize <= 0 ? PageRequest.DefaultPageSize : pageSize,
        };
}
