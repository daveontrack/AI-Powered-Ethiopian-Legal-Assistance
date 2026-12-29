namespace EthiopianLegal.Domain.Enums;

/// <summary>
/// Area of law used to classify a case. Matches the frontend legal area list.
/// </summary>
public enum LegalArea
{
    /// <summary>Civil matters.</summary>
    Civil = 0,

    /// <summary>Criminal matters.</summary>
    Criminal = 1,

    /// <summary>Family matters.</summary>
    Family = 2,

    /// <summary>Labour and employment matters.</summary>
    Labour = 3,

    /// <summary>Commercial matters.</summary>
    Commercial = 4,

    /// <summary>Constitutional matters.</summary>
    Constitutional = 5,

    /// <summary>Administrative matters.</summary>
    Administrative = 6,

    /// <summary>Tenancy matters.</summary>
    Tenancy = 7,

    /// <summary>Succession and inheritance matters.</summary>
    Succession = 8,
}
