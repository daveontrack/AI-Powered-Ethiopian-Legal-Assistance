using EthiopianLegal.Application.Interfaces;

namespace EthiopianLegal.Infrastructure.Time;

/// <summary>
/// <see cref="IClock"/> implementation backed by the system clock.
/// </summary>
public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
