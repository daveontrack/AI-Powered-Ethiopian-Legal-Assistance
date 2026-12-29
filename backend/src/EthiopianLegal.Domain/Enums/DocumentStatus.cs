namespace EthiopianLegal.Domain.Enums;

/// <summary>
/// Upload and processing state of a case document. The backend owns these values;
/// the frontend only displays them.
/// </summary>
public enum DocumentStatus
{
    /// <summary>Metadata saved, file bytes not yet confirmed.</summary>
    Pending = 0,

    /// <summary>File bytes stored and waiting for the virus scan.</summary>
    Uploaded = 1,

    /// <summary>Virus scan or text extraction is running.</summary>
    Processing = 2,

    /// <summary>Stored, scanned and ready to use.</summary>
    Ready = 3,

    /// <summary>File failed the virus scan.</summary>
    Quarantined = 4,

    /// <summary>Processing failed. See the failure reason.</summary>
    Failed = 5,
}
