using Microsoft.Extensions.Configuration;

namespace EthiopianLegal.API.Configuration;

/// <summary>
/// Allowed browser origins of the Next.js frontend, bound from the <c>Frontend</c> section.
/// </summary>
public sealed class FrontendOptions
{
    public const string SectionName = "Frontend";

    /// <summary>Gets the exact origins allowed to call the API.</summary>
    public string[] AllowedOrigins { get; set; } = [];

    /// <summary>
    /// Reads <c>Frontend:AllowedOrigins</c> from an indexed list
    /// (<c>Frontend__AllowedOrigins__0</c>) or from one comma-separated value
    /// (<c>Frontend__AllowedOrigins</c>).
    /// </summary>
    public static string[] Resolve(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        var section = configuration.GetSection(SectionName).GetSection(nameof(AllowedOrigins));
        var origins = new List<string>();

        foreach (var child in section.GetChildren())
        {
            Add(origins, child.Value);
        }

        Add(origins, section.Value);

        return origins
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    private static void Add(List<string> origins, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        origins.AddRange(value.Split(
            ',',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }
}
