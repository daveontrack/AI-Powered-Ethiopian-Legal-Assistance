using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Common.Models;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Domain.ValueObjects;

namespace EthiopianLegal.Application.Cases;

/// <summary>
/// Legal case workflow. A signed-in lawyer owns the cases and manages their
/// lifecycle, legal areas and metadata.
/// </summary>
public sealed class CaseService(
    ICurrentUser currentUser,
    ICaseRepository cases,
    IAuditWriter auditTrail,
    IClock clock)
{
    /// <summary>Creates a new open case.</summary>
    public async Task<LegalCase> CreateAsync(
        CreateCaseInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var ownerId = RequireOwner();
        var clientName = PersonName.Create(input.ClientName);
        var legalAreas = (input.LegalAreas ?? [])
            .Distinct()
            .ToList();

        if (legalAreas.Count == 0)
        {
            throw new ValidationException("legalAreas", "A case needs at least one legal area.");
        }

        var legalCase = LegalCase.Create(
            ownerId,
            input.Title,
            clientName,
            input.Jurisdiction,
            input.Stage,
            input.Side,
            legalAreas);

        legalCase.UpdateDetails(
            otherParties: input.OtherParties,
            forum: input.Forum,
            caseNumber: input.CaseNumber,
            description: input.Description);

        await cases.AddAsync(legalCase, cancellationToken);
        await cases.SaveChangesAsync(cancellationToken);
        await RecordAsync("case.created", legalCase, cancellationToken);
        return legalCase;
    }

    /// <summary>Returns one case owned by the caller.</summary>
    public async Task<LegalCase> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var legalCase = await cases.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException("Legal case", id);

        EnsureOwner(legalCase);
        return legalCase;
    }

    /// <summary>Returns one page of cases for the caller.</summary>
    public async Task<PagedResult<LegalCase>> ListAsync(
        CaseStatus? status,
        Jurisdiction? jurisdiction,
        string? search,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(pageRequest);

        var ownerId = RequireOwner();
        var (page, pageSize) = pageRequest.Normalize();
        var (items, totalCount) = await cases.ListAsync(
            ownerId,
            status,
            jurisdiction,
            string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
            (page - 1) * pageSize,
            pageSize,
            cancellationToken);

        return new PagedResult<LegalCase>(items, page, pageSize, totalCount);
    }

    /// <summary>Returns archived cases.</summary>
    public async Task<IReadOnlyList<LegalCase>> ListArchivedAsync(CancellationToken cancellationToken = default) =>
        await cases.ListByStatusAsync(RequireOwner(), CaseStatus.Archived, cancellationToken);

    /// <summary>Returns closed cases.</summary>
    public async Task<IReadOnlyList<LegalCase>> ListClosedAsync(CancellationToken cancellationToken = default) =>
        await cases.ListByStatusAsync(RequireOwner(), CaseStatus.Closed, cancellationToken);

    /// <summary>Updates the details of a case.</summary>
    public async Task<LegalCase> UpdateAsync(
        Guid id,
        UpdateCaseInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var legalCase = await GetAsync(id, cancellationToken);

        legalCase.UpdateDetails(
            title: input.Title,
            otherParties: input.OtherParties,
            forum: input.Forum,
            caseNumber: input.CaseNumber,
            stage: input.Stage,
            description: input.Description);

        if (input.Status is not null)
        {
            legalCase.ChangeStatus(input.Status.Value, clock.UtcNow);
        }

        if (input.LegalAreas is not null)
        {
            var desired = input.LegalAreas.Distinct().ToList();
            foreach (var area in legalCase.LegalAreas.Select(area => area.LegalArea).ToList())
            {
                if (!desired.Contains(area))
                {
                    legalCase.RemoveLegalArea(area);
                }
            }

            foreach (var area in desired)
            {
                legalCase.AddLegalArea(area);
            }
        }

        await cases.SaveChangesAsync(cancellationToken);
        await RecordAsync("case.updated", legalCase, cancellationToken);
        return legalCase;
    }

    private Guid RequireOwner() =>
        currentUser.UserId ?? throw new DomainException("The access token has no valid user identifier.");

    private void EnsureOwner(LegalCase legalCase)
    {
        if (legalCase.OwnerProfileId != RequireOwner())
        {
            throw new NotFoundException("Legal case", legalCase.Id);
        }
    }

    private Task RecordAsync(string action, LegalCase legalCase, CancellationToken cancellationToken) =>
        auditTrail.RecordAsync(
            action,
            "legal_case",
            legalCase.Id.ToString(),
            currentUser.UserId,
            new { status = legalCase.Status.ToString(), jurisdiction = legalCase.Jurisdiction.ToString() },
            cancellationToken);
}

/// <summary>Input for creating a case.</summary>
public sealed record CreateCaseInput(
    string Title,
    string ClientName,
    string Stage,
    CaseSide Side,
    Jurisdiction Jurisdiction,
    IEnumerable<LegalArea> LegalAreas,
    string? OtherParties = null,
    string? Forum = null,
    string? CaseNumber = null,
    string? Description = null);

/// <summary>Input for updating a case.</summary>
public sealed record UpdateCaseInput(
    string? Title = null,
    string? Stage = null,
    CaseStatus? Status = null,
    string? OtherParties = null,
    string? Forum = null,
    string? CaseNumber = null,
    string? Description = null,
    IEnumerable<LegalArea>? LegalAreas = null);
