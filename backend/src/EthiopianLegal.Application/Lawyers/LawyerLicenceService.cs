using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Common.Models;
using EthiopianLegal.Application.Identity;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Domain.ValueObjects;

namespace EthiopianLegal.Application.Lawyers;

/// <summary>
/// Input of a licence application submission.
/// </summary>
/// <param name="FullName">Name printed on the licence.</param>
/// <param name="Email">Contact email, or <c>null</c> to use the profile email.</param>
/// <param name="PhoneNumber">Optional phone number.</param>
/// <param name="LicenceNumber">Licence number. Unique across applications.</param>
/// <param name="LicenceType">Licence type, for example a federal advocate licence.</param>
/// <param name="ExpiryDate">Licence expiry date.</param>
public sealed record SubmitLicenceApplicationInput(
    string FullName,
    string? Email,
    string? PhoneNumber,
    string LicenceNumber,
    string LicenceType,
    DateOnly ExpiryDate);

/// <summary>
/// Lawyer licence workflow: applicants submit and resubmit a licence application;
/// administrators review, approve, reject or ask for more information.
/// Approval promotes the applicant to the <see cref="UserRole.Lawyer"/> role.
/// </summary>
public sealed class LawyerLicenceService(
    ICurrentUser currentUser,
    UserAccountService accounts,
    IUserProfileRepository profiles,
    ILawyerLicenceRepository applications,
    IAuditWriter auditTrail,
    IClock clock)
{
    /// <summary>Returns the latest licence application of the caller, or <c>null</c>.</summary>
    public async Task<LawyerLicenceApplication?> GetOwnApplicationAsync(CancellationToken cancellationToken = default)
    {
        var profile = await accounts.GetOrCreateProfileAsync(cancellationToken);
        return await applications.FindLatestForApplicantAsync(profile.Id, cancellationToken);
    }

    /// <summary>Submits a new licence application, or resubmits one that needs more information.</summary>
    public async Task<LawyerLicenceApplication> SubmitAsync(
        SubmitLicenceApplicationInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var profile = await accounts.GetOrCreateProfileAsync(cancellationToken);
        var fullName = PersonName.Create(input.FullName);
        var email = input.Email is null ? profile.Email : EmailAddress.Create(input.Email);
        var now = clock.UtcNow;

        var existing = await applications.FindLatestForApplicantAsync(profile.Id, cancellationToken);

        if (existing is not null)
        {
            if (existing.Status == LawyerVerificationStatus.AdditionalInfoRequested)
            {
                existing.UpdateDetails(fullName, email, input.PhoneNumber, input.LicenceNumber, input.LicenceType, input.ExpiryDate);
                existing.Submit(now);

                if (profile.Role == UserRole.Public)
                {
                    profile.ChangeRole(UserRole.LawyerPending);
                }

                await applications.SaveChangesAsync(cancellationToken);
                await RecordAsync("lawyer.licence-resubmitted", existing, cancellationToken);
                return existing;
            }

            if (existing.Status == LawyerVerificationStatus.Rejected)
            {
                throw new ConflictException("A rejected licence application cannot be resubmitted. Contact an administrator.");
            }

            throw new ConflictException("You already have a licence application in progress.");
        }

        var application = LawyerLicenceApplication.CreateDraft(
            profile.Id,
            fullName,
            email,
            input.PhoneNumber,
            input.LicenceNumber,
            input.LicenceType,
            input.ExpiryDate);
        application.Submit(now);

        await applications.AddAsync(application, cancellationToken);

        if (profile.Role == UserRole.Public)
        {
            profile.ChangeRole(UserRole.LawyerPending);
        }

        await applications.SaveChangesAsync(cancellationToken);
        await RecordAsync("lawyer.licence-submitted", application, cancellationToken);
        return application;
    }

    /// <summary>Returns one page of applications for administrators.</summary>
    public async Task<PagedResult<LawyerLicenceApplication>> ListAsync(
        LawyerVerificationStatus? status,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(pageRequest);

        var (page, pageSize) = pageRequest.Normalize();
        var (items, totalCount) = await applications.ListAsync(status, (page - 1) * pageSize, pageSize, cancellationToken);
        return new PagedResult<LawyerLicenceApplication>(items, page, pageSize, totalCount);
    }

    /// <summary>Returns one application for administrators.</summary>
    public async Task<LawyerLicenceApplication> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await applications.FindAsync(id, cancellationToken)
        ?? throw new NotFoundException("Licence application", id);

    /// <summary>Approves a submitted or under-review application and promotes the applicant.</summary>
    public async Task<LawyerLicenceApplication> ApproveAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var reviewerId = RequireReviewer();
        var application = await GetAsync(id, cancellationToken);
        EnsureReviewable(application);

        if (application.Status == LawyerVerificationStatus.Submitted)
        {
            application.StartReview(reviewerId);
        }

        application.Approve(reviewerId, clock.UtcNow);

        var applicant = await RequireApplicantAsync(application, cancellationToken);
        applicant.ChangeRole(UserRole.Lawyer);

        await applications.SaveChangesAsync(cancellationToken);
        await RecordAsync("lawyer.licence-approved", application, cancellationToken);
        return application;
    }

    /// <summary>Rejects a submitted or under-review application.</summary>
    public async Task<LawyerLicenceApplication> RejectAsync(
        Guid id,
        string reason,
        CancellationToken cancellationToken = default)
    {
        var reviewerId = RequireReviewer();
        var application = await GetAsync(id, cancellationToken);
        EnsureReviewable(application);

        if (application.Status == LawyerVerificationStatus.Submitted)
        {
            application.StartReview(reviewerId);
        }

        application.Reject(reviewerId, clock.UtcNow, reason);

        var applicant = await RequireApplicantAsync(application, cancellationToken);
        if (applicant.Role == UserRole.LawyerPending)
        {
            applicant.ChangeRole(UserRole.Public);
        }

        await applications.SaveChangesAsync(cancellationToken);
        await RecordAsync("lawyer.licence-rejected", application, cancellationToken);
        return application;
    }

    /// <summary>Asks the applicant for more information.</summary>
    public async Task<LawyerLicenceApplication> RequestMoreInformationAsync(
        Guid id,
        string note,
        CancellationToken cancellationToken = default)
    {
        var reviewerId = RequireReviewer();
        var application = await GetAsync(id, cancellationToken);
        EnsureReviewable(application);

        if (application.Status == LawyerVerificationStatus.Submitted)
        {
            application.StartReview(reviewerId);
        }

        application.RequestMoreInformation(reviewerId, clock.UtcNow, note);

        await applications.SaveChangesAsync(cancellationToken);
        await RecordAsync("lawyer.licence-info-requested", application, cancellationToken);
        return application;
    }

    private static void EnsureReviewable(LawyerLicenceApplication application)
    {
        if (application.Status is not (LawyerVerificationStatus.Submitted or LawyerVerificationStatus.UnderReview))
        {
            throw new DomainException("Only a submitted or under-review application can be reviewed.");
        }
    }

    private Guid RequireReviewer() =>
        currentUser.UserId ?? throw new DomainException("The access token has no valid user identifier.");

    private async Task<UserProfile> RequireApplicantAsync(
        LawyerLicenceApplication application,
        CancellationToken cancellationToken) =>
        await profiles.FindAsync(application.ApplicantProfileId, cancellationToken)
        ?? throw new NotFoundException("User profile", application.ApplicantProfileId);

    private Task RecordAsync(
        string action,
        LawyerLicenceApplication application,
        CancellationToken cancellationToken) =>
        auditTrail.RecordAsync(
            action,
            "lawyer_licence_application",
            application.Id.ToString(),
            currentUser.UserId,
            new { application.ApplicantProfileId, status = application.Status.ToString() },
            cancellationToken);
}
