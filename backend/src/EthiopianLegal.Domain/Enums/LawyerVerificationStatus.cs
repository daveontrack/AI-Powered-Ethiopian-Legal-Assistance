namespace EthiopianLegal.Domain.Enums;

/// <summary>
/// Review state of a lawyer licence application.
/// </summary>
public enum LawyerVerificationStatus
{
    /// <summary>Started by the applicant. Not yet submitted.</summary>
    Draft = 0,

    /// <summary>Submitted and waiting for an administrator.</summary>
    Submitted = 1,

    /// <summary>An administrator is reviewing the application.</summary>
    UnderReview = 2,

    /// <summary>An administrator asked for more information.</summary>
    AdditionalInfoRequested = 3,

    /// <summary>Approved. The applicant becomes a lawyer.</summary>
    Approved = 4,

    /// <summary>Rejected. The applicant stays a public user.</summary>
    Rejected = 5,
}
