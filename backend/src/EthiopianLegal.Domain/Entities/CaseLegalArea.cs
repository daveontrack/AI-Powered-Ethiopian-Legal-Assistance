using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Domain.Entities;

/// <summary>
/// Join row between a case and one of its legal areas.
/// </summary>
public sealed class CaseLegalArea
{
    /// <summary>Gets or sets the case identifier.</summary>
    public Guid CaseId { get; set; }

    /// <summary>Gets or sets the legal area.</summary>
    public LegalArea LegalArea { get; set; }

    /// <summary>Gets or sets the case.</summary>
    public LegalCase Case { get; set; } = null!;
}
