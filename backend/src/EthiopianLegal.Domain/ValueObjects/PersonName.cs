using EthiopianLegal.Domain.Common;

namespace EthiopianLegal.Domain.ValueObjects;

/// <summary>
/// A person or organisation name. Trimmed, 1 to 200 characters.
/// </summary>
public sealed record PersonName
{
    /// <summary>Maximum accepted length.</summary>
    public const int MaxLength = 200;

    private PersonName(string value) => Value = value;

    /// <summary>Gets the trimmed name.</summary>
    public string Value { get; }

    /// <summary>Creates a name or throws <see cref="DomainException"/>.</summary>
    public static PersonName Create(string? value)
    {
        var trimmed = value?.Trim();

        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new DomainException("A name is required.");
        }

        if (trimmed.Length > MaxLength)
        {
            throw new DomainException($"A name cannot be longer than {MaxLength} characters.");
        }

        return new PersonName(trimmed);
    }

    /// <summary>Returns the underlying value.</summary>
    public override string ToString() => Value;
}
