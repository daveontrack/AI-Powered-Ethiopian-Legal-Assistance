using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Domain.ValueObjects;

namespace EthiopianLegal.Domain.Entities;

/// <summary>
/// Licence application of a lawyer. An administrator reviews it and approves or rejects it.
/// </summary>
public sealed class LawyerLicenceApplication : Entity
{
    private LawyerLicenceApplication()
    {
    }

    private LawyerLicenceApplication(
        Guid applicantProfileId,
        PersonName fullName,
        EmailAddress email,
        string phoneNumber,
        string licenceNumber,
        string licenceType,
        DateOnly expiryDate)
    {
        ApplicantProfileId = applicantProfileId;
        FullName = fullName;
        Email = email;
        PhoneNumber = phoneNumber;
        LicenceNumber = licenceNumber;
        LicenceType = licenceType;
        ExpiryDate = expiryDate;
        Status = LawyerVerificationStatus.Draft;
    }

    /// <summary>Gets the applicant profile identifier.</summary>
    public Guid ApplicantProfileId { get; private set; }

    /// <summary>Gets the applicant profile.</summary>
    public UserProfile? Applicant { get; private set; }

    /// <summary>Gets the name printed on the licence.</summary>
    public PersonName FullName { get; private set; } = null!;

    /// <summary>Gets the contact email.</summary>
    public EmailAddress Email { get; private set; } = null!;

    /// <summary>Gets the contact phone number.</summary>
    public string PhoneNumber { get; private set; } = string.Empty;

    /// <summary>Gets the licence number. Unique across applications.</summary>
    public string LicenceNumber { get; private set; } = string.Empty;

    /// <summary>Gets the licence type, for example a federal or regional advocate licence.</summary>
    public string LicenceType { get; private set; } = string.Empty;

    /// <summary>Gets the licence expiry date.</summary>
    public DateOnly ExpiryDate { get; private set; }

    /// <summary>Gets the review status.</summary>
    public LawyerVerificationStatus Status { get; private set; }

    /// <summary>Gets when the applicant submitted the application.</summary>
    public DateTimeOffset? SubmittedAt { get; private set; }

    /// <summary>Gets when an administrator last reviewed the application.</summary>
    public DateTimeOffset? ReviewedAt { get; private set; }

    /// <summary>Gets the administrator who reviewed the application.</summary>
    public Guid? ReviewerProfileId { get; private set; }

    /// <summary>Gets the review note shown to the applicant.</summary>
    public string? ReviewNotes { get; private set; }

    /// <summary>Creates a draft application.</summary>
    public static LawyerLicenceApplication CreateDraft(
        Guid applicantProfileId,
        PersonName fullName,
        EmailAddress email,
        string? phoneNumber,
        string licenceNumber,
        string licenceType,
        DateOnly expiryDate)
    {
        ArgumentNullException.ThrowIfNull(fullName);
        ArgumentNullException.ThrowIfNull(email);

        if (applicantProfileId == Guid.Empty)
        {
            throw new DomainException("A licence application needs an applicant.");
        }

        EnsureText(licenceNumber, 64, "A licence number is required.");
        EnsureText(licenceType, 100, "A licence type is required.");

        var phone = phoneNumber?.Trim() ?? string.Empty;
        if (phone.Length > 32)
        {
            throw new DomainException("A phone number cannot be longer than 32 characters.");
        }

        return new LawyerLicenceApplication(
            applicantProfileId,
            fullName,
            email,
            phone,
            licenceNumber.Trim(),
            licenceType.Trim(),
            expiryDate);
    }

    /// <summary>Changes the application details while it is a draft or needs more information.</summary>
    public void UpdateDetails(
        PersonName fullName,
        EmailAddress email,
        string? phoneNumber,
        string licenceNumber,
        string licenceType,
        DateOnly expiryDate)
    {
        ArgumentNullException.ThrowIfNull(fullName);
        ArgumentNullException.ThrowIfNull(email);

        if (Status is not (LawyerVerificationStatus.Draft or LawyerVerificationStatus.AdditionalInfoRequested))
        {
            throw new DomainException("Only a draft or an application that needs more information can be changed.");
        }

        EnsureText(licenceNumber, 64, "A licence number is required.");
        EnsureText(licenceType, 100, "A licence type is required.");

        var phone = phoneNumber?.Trim() ?? string.Empty;
        if (phone.Length > 32)
        {
            throw new DomainException("A phone number cannot be longer than 32 characters.");
        }

        FullName = fullName;
        Email = email;
        PhoneNumber = phone;
        LicenceNumber = licenceNumber.Trim();
        LicenceType = licenceType.Trim();
        ExpiryDate = expiryDate;
    }

    /// <summary>Submits the application for review.</summary>
    public void Submit(DateTimeOffset at)
    {
        if (Status is not (LawyerVerificationStatus.Draft or LawyerVerificationStatus.AdditionalInfoRequested))
        {
            throw new DomainException("Only a draft or an application that needs more information can be submitted.");
        }

        if (ExpiryDate <= DateOnly.FromDateTime(at.UtcDateTime))
        {
            throw new DomainException("An expired licence cannot be submitted.");
        }

        Status = LawyerVerificationStatus.Submitted;
        SubmittedAt = at;
        ReviewNotes = null;
    }

    /// <summary>Marks the application as being reviewed.</summary>
    public void StartReview(Guid reviewerProfileId)
    {
        EnsureReviewer(reviewerProfileId);

        if (Status != LawyerVerificationStatus.Submitted)
        {
            throw new DomainException("Only a submitted application can be reviewed.");
        }

        Status = LawyerVerificationStatus.UnderReview;
        ReviewerProfileId = reviewerProfileId;
    }

    /// <summary>Approves the application.</summary>
    public void Approve(Guid reviewerProfileId, DateTimeOffset at)
    {
        EnsureUnderReview(reviewerProfileId);

        Status = LawyerVerificationStatus.Approved;
        ReviewerProfileId = reviewerProfileId;
        ReviewedAt = at;
        ReviewNotes = null;
    }

    /// <summary>Rejects the application.</summary>
    public void Reject(Guid reviewerProfileId, DateTimeOffset at, string reason)
    {
        EnsureUnderReview(reviewerProfileId);
        var note = EnsureReason(reason);

        Status = LawyerVerificationStatus.Rejected;
        ReviewerProfileId = reviewerProfileId;
        ReviewedAt = at;
        ReviewNotes = note;
    }

    /// <summary>Asks the applicant for more information.</summary>
    public void RequestMoreInformation(Guid reviewerProfileId, DateTimeOffset at, string note)
    {
        EnsureUnderReview(reviewerProfileId);
        var trimmed = EnsureReason(note);

        Status = LawyerVerificationStatus.AdditionalInfoRequested;
        ReviewerProfileId = reviewerProfileId;
        ReviewedAt = at;
        ReviewNotes = trimmed;
    }

    private static void EnsureText(string? value, int maxLength, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException(message);
        }

        if (value.Trim().Length > maxLength)
        {
            throw new DomainException($"The value cannot be longer than {maxLength} characters.");
        }
    }

    private static void EnsureReviewer(Guid reviewerProfileId)
    {
        if (reviewerProfileId == Guid.Empty)
        {
            throw new DomainException("A review needs an administrator.");
        }
    }

    private static string EnsureReason(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainException("A note is required.");
        }

        var trimmed = reason.Trim();
        if (trimmed.Length > 2000)
        {
            throw new DomainException("A note cannot be longer than 2000 characters.");
        }

        return trimmed;
    }

    private void EnsureUnderReview(Guid reviewerProfileId)
    {
        EnsureReviewer(reviewerProfileId);

        if (Status != LawyerVerificationStatus.UnderReview)
        {
            throw new DomainException("The application is not under review.");
        }
    }
}
