namespace EthiopianLegal.API.Controllers;

/// <summary>Body of <c>POST /api/v1/documents</c>.</summary>
public sealed record CreateDocumentRequest(
    Guid CaseId,
    string FileName,
    string ContentType,
    long SizeBytes,
    string StorageKey);
