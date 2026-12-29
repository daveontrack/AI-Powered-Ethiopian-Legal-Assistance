namespace EthiopianLegal.Domain.Enums;

/// <summary>
/// Lifecycle state of a legal case.
/// </summary>
public enum CaseStatus
{
    /// <summary>Open and waiting for work.</summary>
    Open = 0,

    /// <summary>Open with work in progress.</summary>
    InProgress = 1,

    /// <summary>Finished and closed.</summary>
    Closed = 2,

    /// <summary>Closed and moved to the archive.</summary>
    Archived = 3,
}
