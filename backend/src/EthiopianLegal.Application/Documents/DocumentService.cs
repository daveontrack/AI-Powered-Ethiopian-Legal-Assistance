using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Application.Documents;

/// <summary>
/// Case document metadata workflow. File bytes live in object storage; this service
/// tracks metadata and processing status.
/// </summary>
public sealed class DocumentService(
    ICurrentUser currentUser,
    ICaseRepository cases,
    IDocumentRepository documents,
    IAuditWriter auditTrail)
{
    /// <summary>Returns documents for a case owned by the caller.</summary>
    public async Task<IReadOnlyList<CaseDocument>> ListByCaseAsync(Guid caseId, CancellationToken cancellationToken = default)
    {
        await EnsureCaseOwnerAsync(caseId, cancellationToken);
        return await documents.ListByCaseAsync(caseId, cancellationToken);
    }

    /// <summary>Returns one document.</summary>
    public async Task<CaseDocument> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var document = await documents.FindAsync(id, cancellationToken)
            ?? throw new NotFoundException("Case document", id);

        await EnsureCaseOwnerAsync(document.CaseId, cancellationToken);
        return document;
    }

    /// <summary>Creates a pending document record.</summary>
    public async Task<CaseDocument> CreateAsync(
        Guid caseId,
        string fileName,
        string contentType,
        long sizeBytes,
        string storageKey,
        CancellationToken cancellationToken = default)
    {
        await EnsureCaseOwnerAsync(caseId, cancellationToken);

        var document = CaseDocument.Create(caseId, fileName, contentType, sizeBytes, storageKey, currentUser.UserId);
        await documents.AddAsync(document, cancellationToken);
        await documents.SaveChangesAsync(cancellationToken);
        await auditTrail.RecordAsync(
            "document.created",
            "case_document",
            document.Id.ToString(),
            currentUser.UserId,
            new { caseId, status = document.Status.ToString() },
            cancellationToken);
        return document;
    }

    private async Task EnsureCaseOwnerAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var legalCase = await cases.FindAsync(caseId, cancellationToken)
            ?? throw new NotFoundException("Legal case", caseId);

        if (legalCase.OwnerProfileId != (currentUser.UserId ?? Guid.Empty))
        {
            throw new NotFoundException("Legal case", caseId);
        }
    }
}
