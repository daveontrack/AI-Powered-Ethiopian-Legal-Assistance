namespace EthiopianLegal.Domain.Enums;

/// <summary>
/// Lifecycle state of a legal source.
/// </summary>
public enum LegalSourceStatus
{
    /// <summary>Being prepared by an administrator. Editable.</summary>
    Draft = 0,

    /// <summary>Submitted for verification. Not editable.</summary>
    InReview = 1,

    /// <summary>Verified by an administrator and ready for publication.</summary>
    Verified = 2,

    /// <summary>Published. Visible in the legal library and research.</summary>
    Published = 3,

    /// <summary>Withdrawn from the library. Can be reviewed and published again.</summary>
    Withdrawn = 4,

    /// <summary>No longer in force. Terminal state.</summary>
    Repealed = 5,
}
