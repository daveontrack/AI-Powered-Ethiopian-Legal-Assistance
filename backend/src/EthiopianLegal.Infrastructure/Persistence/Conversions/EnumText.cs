using System.Text;

namespace EthiopianLegal.Infrastructure.Persistence.Conversions;

/// <summary>
/// Converts enum values to snake_case text for PostgreSQL columns, for example
/// <c>InProgress</c> becomes <c>in_progress</c>. This keeps database values the same as
/// the values the API and the frontend use.
/// </summary>
public static class EnumText
{
    /// <summary>Returns the snake_case storage value of an enum member.</summary>
    public static string ToStorage<TEnum>(TEnum value)
        where TEnum : struct, Enum
        => ToSnakeCase(value.ToString());

    /// <summary>Reads a snake_case storage value back to an enum member.</summary>
    public static TEnum Parse<TEnum>(string value)
        where TEnum : struct, Enum
    {
        foreach (var candidate in Enum.GetValues<TEnum>())
        {
            if (string.Equals(ToStorage(candidate), value, StringComparison.Ordinal))
            {
                return candidate;
            }
        }

        throw new InvalidOperationException($"'{value}' is not a known {typeof(TEnum).Name} value.");
    }

    /// <summary>Converts a PascalCase name to snake_case.</summary>
    public static string ToSnakeCase(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        var builder = new StringBuilder(name.Length + 8);

        for (var index = 0; index < name.Length; index++)
        {
            var current = name[index];

            if (char.IsUpper(current) && index > 0)
            {
                var previous = name[index - 1];
                var nextIsLower = index + 1 < name.Length && char.IsLower(name[index + 1]);

                if (char.IsLower(previous) || char.IsDigit(previous) || (char.IsUpper(previous) && nextIsLower))
                {
                    builder.Append('_');
                }
            }

            builder.Append(char.ToLowerInvariant(current));
        }

        return builder.ToString();
    }
}
