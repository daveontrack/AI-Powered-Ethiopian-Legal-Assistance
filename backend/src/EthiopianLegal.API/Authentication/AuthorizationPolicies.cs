namespace EthiopianLegal.API.Authentication;

/// <summary>
/// Names and requirements of the authorization policies used by controllers.
/// Roles come only from Supabase <c>app_metadata.role</c>.
/// </summary>
public static class AuthorizationPolicies
{
    /// <summary>Any signed-in user with an active account.</summary>
    public const string Authenticated = "Authenticated";

    /// <summary>Lawyer workspace access: <c>lawyer</c>, <c>admin</c> or <c>super_admin</c>.</summary>
    public const string Lawyer = "Lawyer";

    /// <summary>Administration access: <c>admin</c> or <c>super_admin</c>.</summary>
    public const string Admin = "Admin";

    /// <summary>Configuration access: <c>super_admin</c> only.</summary>
    public const string SuperAdmin = "SuperAdmin";
}
