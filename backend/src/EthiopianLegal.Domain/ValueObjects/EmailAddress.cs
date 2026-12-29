using System.Net.Mail;
using EthiopianLegal.Domain.Common;

namespace EthiopianLegal.Domain.ValueObjects;

/// <summary>
/// An email address. Stored trimmed and lower case.
/// </summary>
public sealed record EmailAddress
{
    /// <summary>Maximum accepted length.</summary>
    public const int MaxLength = 320;

    private EmailAddress(string value) => Value = value;

    /// <summary>Gets the normalised address.</summary>
    public string Value { get; }

    /// <summary>Creates an address or throws <see cref="DomainException"/>.</summary>
    public static EmailAddress Create(string? value)
    {
        var trimmed = value?.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(trimmed) || trimmed.Length > MaxLength)
        {
            throw new DomainException("A valid email address is required.");
        }

        try
        {
            var parsed = new MailAddress(trimmed);
            if (!string.Equals(parsed.Address, trimmed, StringComparison.Ordinal))
            {
                throw new DomainException("A valid email address is required.");
            }
        }
        catch (FormatException)
        {
            throw new DomainException("A valid email address is required.");
        }

        return new EmailAddress(trimmed);
    }

    /// <summary>Returns the underlying value.</summary>
    public override string ToString() => Value;
}
