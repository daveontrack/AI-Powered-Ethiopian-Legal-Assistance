namespace EthiopianLegal.Domain.Enums;

/// <summary>
/// Research indexing state of a legal source.
/// </summary>
public enum LegalIndexStatus
{
    /// <summary>Not in the research index.</summary>
    NotIndexed = 0,

    /// <summary>Published and waiting for indexing.</summary>
    Pending = 1,

    /// <summary>Articles are in the research index and searchable.</summary>
    Indexed = 2,

    /// <summary>Indexing failed. See the index note.</summary>
    Failed = 3,
}
