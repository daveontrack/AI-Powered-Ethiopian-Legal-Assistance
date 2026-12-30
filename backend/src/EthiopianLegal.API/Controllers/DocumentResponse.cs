using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.API.Controllers;

/// <summary>API representation of a case document.</summary>
public sealed record DocumentResponse(
    Guid Id,
    Guid CaseId,
    string FileName,
    string ContentType,
    long SizeBytes,
    string StorageKey,
    string? ChecksumSha256,
    DocumentStatus Status,
    string? FailureReason,
    DateTimeOffset? ProcessedAt,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    public static DocumentResponse From(CaseDocument document) =>
        new(
            document.Id,
            document.CaseId,
            document.FileName,
            document.ContentType,
            document.SizeBytes,
            document.StorageKey,
            document.ChecksumSha256,
            document.Status,
            document.FailureReason,
            document.ProcessedAt,
            document.CreatedAt,
            document.UpdatedAt);
}
