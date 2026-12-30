using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Domain.Entities;

public sealed class SystemConfiguration : Entity
{
    private SystemConfiguration() { }
    private SystemConfiguration(string key, ConfigCategory category, string value)
    {
        Key = key;
        Category = category;
        Value = value;
        IsActive = true;
    }
    public string Key { get; private set; } = string.Empty;
    public ConfigCategory Category { get; private set; }
    public string Value { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public Guid? UpdatedBy { get; private set; }
    public List<ConfigurationChange> Changes { get; private set; } = [];

    public static SystemConfiguration Create(string key, ConfigCategory category, string value)
    {
        if (string.IsNullOrWhiteSpace(key)) throw new DomainException("A configuration key is required.");
        return new SystemConfiguration(key.Trim(), category, value);
    }
    public void Update(string value, Guid updatedBy)
    {
        Value = value;
        UpdatedBy = updatedBy;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
    public void SetActive(bool active) => IsActive = active;
}
