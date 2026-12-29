using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Infrastructure.Persistence.Conversions;

namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Licence application as returned by the lawyer and admin endpoints.
/// </summary>
public sealed record LawyerLicenceApplicationResponse(
    Guid Id,
    Guid ApplicantProfileId,
    string FullName,
    string Email,
    string? PhoneNumber,
    string LicenceNumber,
    string LicenceType,
    DateOnly ExpiryDate,
    string Status,
    DateTimeOffset? SubmittedAt,
    DateTimeOffset? ReviewedAt,
    Guid? ReviewerProfileId,
    string? ReviewNotes,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    /// <summary>Builds the response from a domain entity.</summary>
    public static LawyerLicenceApplicationResponse From(LawyerLicenceApplication application)
    {
        ArgumentNullException.ThrowIfNull(application);

        return new LawyerLicenceApplicationResponse(
            Id: application.Id,
            ApplicantProfileId: application.ApplicantProfileId,
            FullName: application.FullName.Value,
            Email: application.Email.Value,
            PhoneNumber: application.PhoneNumber.Length == 0 ? null : application.PhoneNumber,
            LicenceNumber: application.LicenceNumber,
            LicenceType: application.LicenceType,
            ExpiryDate: application.ExpiryDate,
            Status: EnumText.ToStorage(application.Status),
            SubmittedAt: application.SubmittedAt,
            ReviewedAt: application.ReviewedAt,
            ReviewerProfileId: application.ReviewerProfileId,
            ReviewNotes: application.ReviewNotes,
            CreatedAt: application.CreatedAt,
            UpdatedAt: application.UpdatedAt);
    }
}
