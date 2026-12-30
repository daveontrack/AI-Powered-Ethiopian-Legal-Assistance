using EthiopianLegal.Domain.Common;

namespace EthiopianLegal.Domain.Entities;

public sealed class ConfigurationChange : Entity
{
    public Guid SystemConfigurationId { get; set; }
    public Guid? ChangedBy { get; set; }
    public string? PreviousValue { get; set; }
    public string NewValue { get; set; } = string.Empty;
    public DateTimeOffset ChangedAt { get; set; } = DateTimeOffset.UtcNow;
    public SystemConfiguration SystemConfiguration { get; set; } = null!;
}
