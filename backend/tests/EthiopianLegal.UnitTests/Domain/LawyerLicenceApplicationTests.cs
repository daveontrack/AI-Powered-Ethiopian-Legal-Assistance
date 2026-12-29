using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Domain.ValueObjects;

namespace EthiopianLegal.UnitTests.Domain;

public sealed class LawyerLicenceApplicationTests
{
    private readonly Guid applicantId = Guid.NewGuid();
    private readonly Guid reviewerId = Guid.NewGuid();
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void CreateDraft_StartsAsDraft()
    {
        var application = CreateDraft();

        Assert.Equal(LawyerVerificationStatus.Draft, application.Status);
        Assert.Null(application.SubmittedAt);
        Assert.Equal("ADV-001", application.LicenceNumber);
    }

    [Fact]
    public void CreateDraft_RequiresApplicant()
    {
        Assert.Throws<DomainException>(() => LawyerLicenceApplication.CreateDraft(
            Guid.Empty,
            PersonName.Create("Abebe"),
            EmailAddress.Create("abebe@example.com"),
            "0911000000",
            "ADV-001",
            "Federal advocate",
            Expiry()));
    }

    [Fact]
    public void CreateDraft_RequiresLicenceDetails()
    {
        Assert.Throws<DomainException>(() => LawyerLicenceApplication.CreateDraft(
            applicantId,
            PersonName.Create("Abebe"),
            EmailAddress.Create("abebe@example.com"),
            "0911000000",
            " ",
            "Federal advocate",
            Expiry()));
    }

    [Fact]
    public void Submit_MovesToSubmitted()
    {
        var application = CreateDraft();

        application.Submit(Now);

        Assert.Equal(LawyerVerificationStatus.Submitted, application.Status);
        Assert.Equal(Now, application.SubmittedAt);
    }

    [Fact]
    public void Submit_RejectsExpiredLicence()
    {
        var application = CreateDraft(expiry: new DateOnly(2026, 1, 1));

        Assert.Throws<DomainException>(() => application.Submit(Now));
        Assert.Equal(LawyerVerificationStatus.Draft, application.Status);
    }

    [Fact]
    public void Submit_RejectsAlreadySubmittedApplication()
    {
        var application = CreateDraft();
        application.Submit(Now);

        Assert.Throws<DomainException>(() => application.Submit(Now.AddDays(1)));
    }

    [Fact]
    public void Approve_RequiresReview()
    {
        var application = CreateDraft();
        application.Submit(Now);

        Assert.Throws<DomainException>(() => application.Approve(reviewerId, Now.AddDays(1)));
    }

    [Fact]
    public void Approve_AfterReview_SetsReviewerAndTimestamp()
    {
        var application = ReviewedApplication();

        application.Approve(reviewerId, Now.AddDays(1));

        Assert.Equal(LawyerVerificationStatus.Approved, application.Status);
        Assert.Equal(reviewerId, application.ReviewerProfileId);
        Assert.Equal(Now.AddDays(1), application.ReviewedAt);
    }

    [Fact]
    public void Reject_RequiresReason()
    {
        var application = ReviewedApplication();

        Assert.Throws<DomainException>(() => application.Reject(reviewerId, Now.AddDays(1), " "));
        Assert.Equal(LawyerVerificationStatus.UnderReview, application.Status);
    }

    [Fact]
    public void RequestMoreInformation_AllowsNewSubmission()
    {
        var application = ReviewedApplication();

        application.RequestMoreInformation(reviewerId, Now.AddDays(1), "Send the renewed licence.");
        application.Submit(Now.AddDays(2));

        Assert.Equal(LawyerVerificationStatus.Submitted, application.Status);
        Assert.Null(application.ReviewNotes);
    }

    [Fact]
    public void StartReview_RejectsDraft()
    {
        var application = CreateDraft();

        Assert.Throws<DomainException>(() => application.StartReview(reviewerId));
    }

    private LawyerLicenceApplication ReviewedApplication()
    {
        var application = CreateDraft();
        application.Submit(Now);
        application.StartReview(reviewerId);
        return application;
    }

    private static DateOnly Expiry() => new(2028, 12, 31);

    private LawyerLicenceApplication CreateDraft(DateOnly? expiry = null) =>
        LawyerLicenceApplication.CreateDraft(
            applicantId,
            PersonName.Create("Abebe Bikila"),
            EmailAddress.Create("abebe@example.com"),
            "0911000000",
            "ADV-001",
            "Federal advocate",
            expiry ?? Expiry());
}
