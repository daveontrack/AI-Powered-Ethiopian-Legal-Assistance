namespace EthiopianLegal.Domain.Entities;

/// <summary>
/// Link between two related cases. The direction does not change the meaning.
/// </summary>
public sealed class CaseRelation
{
    /// <summary>Gets or sets the source case identifier.</summary>
    public Guid SourceCaseId { get; set; }

    /// <summary>Gets or sets the related case identifier.</summary>
    public Guid TargetCaseId { get; set; }

    /// <summary>Gets or sets the source case.</summary>
    public LegalCase SourceCase { get; set; } = null!;

    /// <summary>Gets or sets the target case.</summary>
    public LegalCase TargetCase { get; set; } = null!;
}
