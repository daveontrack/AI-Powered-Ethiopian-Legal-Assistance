using System.ComponentModel.DataAnnotations;

namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Status of the caller licence application.
/// </summary>
/// <param name="Status">Application status, or <c>not_submitted</c> when there is none.</param>
/// <param name="Application">Latest application, or <c>null</c> when there is none.</param>
public sealed record LicenceStatusResponse(
    string Status,
    LawyerLicenceApplicationResponse? Application);

/// <summary>
/// Body of <c>POST /api/v1/lawyers/licence-application</c>.
/// </summary>
public sealed class SubmitLicenceApplicationRequest
{
    /// <summary>Gets the name printed on the licence.</summary>
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string FullName { get; init; } = string.Empty;

    /// <summary>Gets the contact email. Defaults to the profile email when omitted.</summary>
    [EmailAddress]
    [StringLength(320)]
    public string? Email { get; init; }

    /// <summary>Gets the optional phone number.</summary>
    [StringLength(32)]
    public string? PhoneNumber { get; init; }

    /// <summary>Gets the licence number.</summary>
    [Required]
    [StringLength(64, MinimumLength = 1)]
    public string LicenceNumber { get; init; } = string.Empty;

    /// <summary>Gets the licence type.</summary>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string LicenceType { get; init; } = string.Empty;

    /// <summary>Gets the licence expiry date.</summary>
    [Required]
    public DateOnly? ExpiryDate { get; init; }
}

/// <summary>
/// Body of <c>POST /api/v1/admin/licence-applications/{id}/reject</c>.
/// </summary>
public sealed class RejectLicenceApplicationRequest
{
    /// <summary>Gets the reason shown to the applicant.</summary>
    [Required]
    [StringLength(2000, MinimumLength = 1)]
    public string Reason { get; init; } = string.Empty;
}

/// <summary>
/// Body of <c>POST /api/v1/admin/licence-applications/{id}/request-info</c>.
/// </summary>
public sealed class RequestLicenceInfoRequest
{
    /// <summary>Gets the note shown to the applicant.</summary>
    [Required]
    [StringLength(2000, MinimumLength = 1)]
    public string Note { get; init; } = string.Empty;
}
