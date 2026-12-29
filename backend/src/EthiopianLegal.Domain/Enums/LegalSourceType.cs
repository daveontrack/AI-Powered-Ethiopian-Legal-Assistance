namespace EthiopianLegal.Domain.Enums;

/// <summary>
/// Kind of official legal source.
/// </summary>
public enum LegalSourceType
{
    /// <summary>Constitution.</summary>
    Constitution = 0,

    /// <summary>Proclamation.</summary>
    Proclamation = 1,

    /// <summary>Regulation.</summary>
    Regulation = 2,

    /// <summary>Directive.</summary>
    Directive = 3,

    /// <summary>Guideline.</summary>
    Guideline = 4,

    /// <summary>Other official source.</summary>
    Other = 5,
}
