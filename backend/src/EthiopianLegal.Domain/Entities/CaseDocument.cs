using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Domain.Entities;

/// <summary>
/// Metadata of a document attached to a case. The file bytes live in object storage;
/// the backend sets the scan and processing status and the frontend only displays it.
/// </summary>
public sealed class CaseDocument : Entity
{
    /// <summary>Maximum accepted file size: 25 MB.</summary>
    public const long MaxSizeBytes = 25L * 1024 * 1024;

    private CaseDocument()
    {
    }

    private CaseDocument(
        Guid caseId,
        string fileName,
        string contentType,
        long sizeBytes,
        string storageKey,
        Guid? uploadedByProfileId)
    {
        CaseId = caseId;
        FileName = fileName;
        ContentType = contentType;
        SizeBytes = sizeBytes;
        StorageKey = storageKey;
        UploadedByProfileId = uploadedByProfileId;
        Status = DocumentStatus.Pending;
    }

    /// <summary>Gets the case identifier.</summary>
    public Guid CaseId { get; private set; }

    /// <summary>Gets the case.</summary>
    public LegalCase? Case { get; private set; }

    /// <summary>Gets the original file name.</summary>
    public string FileName { get; private set; } = string.Empty;

    /// <summary>Gets the MIME type.</summary>
    public string ContentType { get; private set; } = string.Empty;

    /// <summary>Gets the file size in bytes. At most 25 MB.</summary>
    public long SizeBytes { get; private set; }

    /// <summary>Gets the object storage key.</summary>
    public string StorageKey { get; private set; } = string.Empty;

    /// <summary>Gets the optional SHA-256 checksum.</summary>
    public string? ChecksumSha256 { get; private set; }

    /// <summary>Gets the processing status.</summary>
    public DocumentStatus Status { get; private set; }

    /// <summary>Gets the profile that uploaded the file.</summary>
    public Guid? UploadedByProfileId { get; private set; }

    /// <summary>Gets the reason for a quarantine or failure.</summary>
    public string? FailureReason { get; private set; }

    /// <summary>Gets when processing finished.</summary>
    public DateTimeOffset? ProcessedAt { get; private set; }

    /// <summary>Creates a pending document record.</summary>
    public static CaseDocument Create(
        Guid caseId,
        string fileName,
        string contentType,
        long sizeBytes,
        string storageKey,
        Guid? uploadedByProfileId = null)
    {
        if (caseId == Guid.Empty)
        {
            throw new DomainException("A document needs a case.");
        }

        if (sizeBytes <= 0 || sizeBytes > MaxSizeBytes)
        {
            throw new DomainException("A file must be larger than 0 bytes and at most 25 MB.");
        }

        return new CaseDocument(
            caseId,
            RequireText(fileName, 260, "A file name is required."),
            RequireText(contentType, 100, "A content type is required."),
            sizeBytes,
            RequireText(storageKey, 500, "A storage key is required."),
            uploadedByProfileId);
    }

    /// <summary>Records the checksum calculated after the upload.</summary>
    public void SetChecksum(string checksumSha256)
    {
        ChecksumSha256 = RequireText(checksumSha256, 64, "A checksum is required.");
    }

    /// <summary>Marks the file as stored and queued for scanning.</summary>
    public void MarkUploaded() => Status = DocumentStatus.Uploaded;

    /// <summary>Marks the file as being scanned or extracted.</summary>
    public void MarkProcessing() => Status = DocumentStatus.Processing;

    /// <summary>Marks the file as stored, scanned and ready.</summary>
    public void MarkReady(DateTimeOffset at)
    {
        Status = DocumentStatus.Ready;
        ProcessedAt = at;
        FailureReason = null;
    }

    /// <summary>Marks the file as quarantined by the virus scan.</summary>
    public void MarkQuarantined(string reason)
    {
        Status = DocumentStatus.Quarantined;
        FailureReason = RequireText(reason, 500, "A quarantine reason is required.");
    }

    /// <summary>Marks processing as failed.</summary>
    public void MarkFailed(string reason)
    {
        Status = DocumentStatus.Failed;
        FailureReason = RequireText(reason, 500, "A failure reason is required.");
    }

    private static string RequireText(string value, int maxLength, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException(message);
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new DomainException($"The value cannot be longer than {maxLength} characters.");
        }

        return trimmed;
    }
}
