namespace EthiopianLegal.API.Authentication;

/// <summary>
/// Names of the authorization policies used by controllers.
/// </summary>
public static class AuthorizationPolicies
{
    /// <summary>Any signed-in user.</summary>
    public const string Authenticated = "Authenticated";

    /// <summary>Verified lawyer (Supabase <c>app_metadata.role</c> is <c>lawyer</c>).</summary>
    public const string Lawyer = "Lawyer";

    /// <summary>Administrator (Supabase <c>app_metadata.role</c> is <c>admin</c> or <c>super_admin</c>).</summary>
    public const string Admin = "Admin";
}
