namespace EthiopianLegal.Domain.Enums;

/// <summary>
/// Side the client takes in a case.
/// </summary>
public enum CaseSide
{
    /// <summary>Party that files the claim.</summary>
    Plaintiff = 0,

    /// <summary>Party that answers the claim.</summary>
    Defendant = 1,

    /// <summary>Party that files an application.</summary>
    Applicant = 2,

    /// <summary>Party that answers an application.</summary>
    Respondent = 3,

    /// <summary>Side not yet known.</summary>
    Unknown = 4,
}
