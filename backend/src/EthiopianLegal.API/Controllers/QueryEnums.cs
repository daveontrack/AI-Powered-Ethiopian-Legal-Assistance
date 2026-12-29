using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Infrastructure.Persistence.Conversions;

namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Parses enum query parameters written in snake_case or PascalCase.
/// Unknown values raise a validation error (HTTP 422).
/// </summary>
internal static class QueryEnums
{
    public static TEnum? ParseOptional<TEnum>(string? value, string field)
        where TEnum : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();

        if (char.IsDigit(trimmed[0]))
        {
            throw new ValidationException(field, $"Unknown {field} value.");
        }

        if (Enum.TryParse<TEnum>(trimmed, ignoreCase: true, out var parsed) && Enum.IsDefined(parsed))
        {
            return parsed;
        }

        try
        {
            return EnumText.Parse<TEnum>(trimmed);
        }
        catch (InvalidOperationException)
        {
            throw new ValidationException(field, $"Unknown {field} value.");
        }
    }
}
