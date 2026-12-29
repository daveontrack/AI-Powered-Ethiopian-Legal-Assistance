namespace EthiopianLegal.Domain.Enums;

/// <summary>
/// Account role. Values match the Supabase <c>app_metadata.role</c> claim.
/// </summary>
public enum UserRole
{
    /// <summary>Citizen or public user. No workspace access.</summary>
    Public = 0,

    /// <summary>Lawyer applicant whose licence is not yet approved.</summary>
    LawyerPending = 1,

    /// <summary>Verified lawyer with workspace access.</summary>
    Lawyer = 2,

    /// <summary>Administrator.</summary>
    Admin = 3,

    /// <summary>Super administrator with configuration access.</summary>
    SuperAdmin = 4,
}
