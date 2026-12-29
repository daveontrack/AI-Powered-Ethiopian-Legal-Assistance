namespace EthiopianLegal.Application.Interfaces;

/// <summary>
/// Supplies the current time so that use cases and tests do not call <see cref="DateTimeOffset.UtcNow"/> directly.
/// </summary>
public interface IClock
{
    /// <summary>Gets the current UTC time.</summary>
    DateTimeOffset UtcNow { get; }
}
