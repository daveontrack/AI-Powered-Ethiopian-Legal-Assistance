using EthiopianLegal.API.Authentication;
using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Common.Models;
using EthiopianLegal.Application.Library;
using EthiopianLegal.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Administration endpoints for the legal library: source metadata, versions, articles,
/// verification, publication, withdrawal, repeal and research indexing.
/// All routes need the <see cref="AuthorizationPolicies.Admin"/> policy.
/// </summary>
[ApiController]
[Authorize(Policy = AuthorizationPolicies.Admin)]
[Route(ApiRoutes.Base + "/admin/library/sources")]
[Tags("Admin - Legal library")]
public sealed class AdminLibrarySourcesController(LegalLibraryService library) : ControllerBase
{
    /// <summary>Creates a draft legal source.</summary>
    [HttpPost]
    [Produces("application/json")]
    [ProducesResponseType<LegalSourceDetailResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<LegalSourceDetailResponse>> CreateAsync(
        [FromBody] LegalSourceMetadataRequest request,
        CancellationToken cancellationToken)
    {
        var source = await library.CreateSourceAsync(ToInput(request), cancellationToken);
        return Created(
            $"{ApiRoutes.Base}/admin/library/sources/{source.Id}",
            LegalSourceDetailResponse.From(source));
    }

    /// <summary>Lists sources with optional filters and paging.</summary>
    [HttpGet]
    [Produces("application/json")]
    [ProducesResponseType<PagedResult<LegalSourceSummaryResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<LegalSourceSummaryResponse>>> ListAsync(
        [FromQuery] string? status,
        [FromQuery] string? jurisdiction,
        [FromQuery] string? type,
        [FromQuery] string? search,
        [FromQuery] int page,
        [FromQuery] int pageSize,
        CancellationToken cancellationToken)
    {
        var result = await library.ListSourcesAsync(
            QueryEnums.ParseOptional<EthiopianLegal.Domain.Enums.LegalSourceStatus>(status, "status"),
            QueryEnums.ParseOptional<EthiopianLegal.Domain.Enums.Jurisdiction>(jurisdiction, "jurisdiction"),
            QueryEnums.ParseOptional<EthiopianLegal.Domain.Enums.LegalSourceType>(type, "type"),
            search,
            CreatePageRequest(page, pageSize),
            cancellationToken);

        return Ok(MapPage(result));
    }

    /// <summary>Returns a source with its versions and articles.</summary>
    [HttpGet("{id:guid}")]
    [Produces("application/json")]
    [ProducesResponseType<LegalSourceDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LegalSourceDetailResponse>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var source = await library.GetSourceAsync(id, cancellationToken);
        return Ok(LegalSourceDetailResponse.From(source));
    }

    /// <summary>Updates metadata of a draft or withdrawn source.</summary>
    [HttpPut("{id:guid}")]
    [Produces("application/json")]
    [ProducesResponseType<LegalSourceDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LegalSourceDetailResponse>> UpdateAsync(
        Guid id,
        [FromBody] LegalSourceMetadataRequest request,
        CancellationToken cancellationToken)
    {
        var source = await library.UpdateMetadataAsync(id, ToInput(request), cancellationToken);
        return Ok(LegalSourceDetailResponse.From(source));
    }

    /// <summary>Adds a new version with articles to a draft or withdrawn source.</summary>
    [HttpPost("{id:guid}/versions")]
    [Produces("application/json")]
    [ProducesResponseType<LegalSourceDetailResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<LegalSourceDetailResponse>> AddVersionAsync(
        Guid id,
        [FromBody] AddLegalSourceVersionRequest request,
        CancellationToken cancellationToken)
    {
        var input = new AddLegalSourceVersionInput(
            request.ChangeNote,
            request.EffectiveFrom,
            request.Articles
                .Select(article => new LegalArticleInput(article.ArticleNumber, article.Heading, article.Content, article.Sequence))
                .ToList());

        var source = await library.AddVersionAsync(id, input, cancellationToken);
        return Created(
            $"{ApiRoutes.Base}/admin/library/sources/{source.Id}",
            LegalSourceDetailResponse.From(source));
    }

    /// <summary>Submits a draft or withdrawn source for verification.</summary>
    [HttpPost("{id:guid}/submit-review")]
    [Produces("application/json")]
    [ProducesResponseType<LegalSourceDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<ActionResult<LegalSourceDetailResponse>> SubmitForReviewAsync(Guid id, CancellationToken cancellationToken) =>
        RunTransitionAsync(id, (service, token) => service.SubmitForReviewAsync(id, token), cancellationToken);

    /// <summary>Verifies a source that is in review.</summary>
    [HttpPost("{id:guid}/verify")]
    [Produces("application/json")]
    [ProducesResponseType<LegalSourceDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<ActionResult<LegalSourceDetailResponse>> VerifyAsync(Guid id, CancellationToken cancellationToken) =>
        RunTransitionAsync(id, (service, token) => service.VerifyAsync(id, token), cancellationToken);

    /// <summary>Publishes a verified source and queues it for indexing.</summary>
    [HttpPost("{id:guid}/publish")]
    [Produces("application/json")]
    [ProducesResponseType<LegalSourceDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<ActionResult<LegalSourceDetailResponse>> PublishAsync(Guid id, CancellationToken cancellationToken) =>
        RunTransitionAsync(id, (service, token) => service.PublishAsync(id, token), cancellationToken);

    /// <summary>Withdraws a published source.</summary>
    [HttpPost("{id:guid}/withdraw")]
    [Produces("application/json")]
    [ProducesResponseType<LegalSourceDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<ActionResult<LegalSourceDetailResponse>> WithdrawAsync(Guid id, CancellationToken cancellationToken) =>
        RunTransitionAsync(id, (service, token) => service.WithdrawAsync(id, token), cancellationToken);

    /// <summary>Repeals a published or withdrawn source.</summary>
    [HttpPost("{id:guid}/repeal")]
    [Produces("application/json")]
    [ProducesResponseType<LegalSourceDetailResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<ActionResult<LegalSourceDetailResponse>> RepealAsync(Guid id, CancellationToken cancellationToken) =>
        RunTransitionAsync(id, (service, token) => service.RepealAsync(id, token), cancellationToken);

    /// <summary>Runs the research indexing step for a published source.</summary>
    [HttpPost("{id:guid}/index")]
    [Produces("application/json")]
    [ProducesResponseType<LegalIndexingStatusResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LegalIndexingStatusResponse>> IndexAsync(Guid id, CancellationToken cancellationToken)
    {
        var source = await library.IndexAsync(id, cancellationToken);
        return Ok(LegalIndexingStatusResponse.From(source));
    }

    /// <summary>Returns the research indexing status of a source.</summary>
    [HttpGet("{id:guid}/indexing-status")]
    [Produces("application/json")]
    [ProducesResponseType<LegalIndexingStatusResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LegalIndexingStatusResponse>> GetIndexingStatusAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var source = await library.GetSourceAsync(id, cancellationToken);
        return Ok(LegalIndexingStatusResponse.From(source));
    }

    private async Task<ActionResult<LegalSourceDetailResponse>> RunTransitionAsync(
        Guid id,
        Func<LegalLibraryService, CancellationToken, Task<LegalSource>> transition,
        CancellationToken cancellationToken)
    {
        var source = await transition(library, cancellationToken);
        return Ok(LegalSourceDetailResponse.From(source));
    }

    private static LegalSourceMetadataInput ToInput(LegalSourceMetadataRequest request) =>
        new(
            request.Title,
            request.Jurisdiction!.Value,
            request.SourceType!.Value,
            request.ReferenceNumber,
            request.IssuingBody,
            request.LanguageCode,
            request.Summary,
            request.PublicationDate,
            request.EffectiveDate);

    private static PageRequest CreatePageRequest(int page, int pageSize) =>
        new()
        {
            Page = page <= 0 ? 1 : page,
            PageSize = pageSize <= 0 ? PageRequest.DefaultPageSize : pageSize,
        };

    private static PagedResult<LegalSourceSummaryResponse> MapPage(PagedResult<LegalSource> result) =>
        new(
            result.Items.Select(LegalSourceSummaryResponse.From).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
}
