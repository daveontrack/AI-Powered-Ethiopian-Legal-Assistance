namespace EthiopianLegal.Domain.Common;

/// <summary>
/// Base type for all persisted entities.
/// </summary>
public abstract class Entity
{
    /// <summary>Gets or sets the entity identifier.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Gets or sets the creation timestamp (UTC). Set by the persistence layer.</summary>
    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>Gets or sets the last update timestamp (UTC). Set by the persistence layer.</summary>
    public DateTimeOffset UpdatedAt { get; set; }
}
