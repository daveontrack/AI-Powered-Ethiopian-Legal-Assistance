namespace EthiopianLegal.API.Configuration;

/// <summary>
/// Supabase project settings bound from the <c>Supabase</c> section.
/// The URL and publishable key are public values; never put the database password here.
/// </summary>
public sealed class SupabaseOptions
{
    public const string SectionName = "Supabase";

    /// <summary>Gets or sets the project URL, for example <c>https://project.supabase.co</c>.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>Gets or sets the required token audience. Supabase uses <c>authenticated</c>.</summary>
    public string Audience { get; set; } = "authenticated";

    /// <summary>Gets or sets a value that indicates whether the auth metadata must use HTTPS.</summary>
    public bool RequireHttpsMetadata { get; set; } = true;

    /// <summary>Gets the OpenID Connect authority of the Supabase auth server.</summary>
    public string Authority => $"{Url.TrimEnd('/')}/auth/v1";
}
