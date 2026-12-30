using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Common.Models;
using EthiopianLegal.Application.Identity;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Application.Lawyers;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Domain.ValueObjects;

namespace EthiopianLegal.UnitTests.Lawyers;

public sealed class LawyerLicenceServiceTests
{
    private readonly Guid applicantId = Guid.NewGuid();
    private readonly Guid reviewerId = Guid.NewGuid();
    private readonly DateTimeOffset now = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
    private readonly FakeCurrentUser currentUser = new();
    private readonly FakeProfileRepository profiles = new();
    private readonly FakeLicenceRepository applications = new();
    private readonly FakeAuditWriter auditWriter = new();

    public LawyerLicenceServiceTests()
    {
        currentUser.UserId = applicantId;
        currentUser.Email = "applicant@example.com";
        currentUser.Role = "public";
    }

    [Fact]
    public async Task Submit_NewApplication_CreatesSubmittedAndSetsPendingRole()
    {
        var service = CreateService();

        var application = await service.SubmitAsync(CreateInput(), TestContext.Current.CancellationToken);

        Assert.Equal(LawyerVerificationStatus.Submitted, application.Status);
        Assert.Equal(applicantId, application.ApplicantProfileId);
        Assert.Equal("LIC-001", application.LicenceNumber);
        Assert.Equal(now, application.SubmittedAt);
        Assert.Equal(UserRole.LawyerPending, profiles.Items.Single().Role);
        Assert.Equal(1, applications.SaveCount);
        Assert.Equal(["identity.profile-created", "lawyer.licence-submitted"], auditWriter.Actions);
    }

    [Fact]
    public async Task Submit_UsesProfileEmailWhenEmailIsMissing()
    {
        var service = CreateService();

        var application = await service.SubmitAsync(CreateInput(email: null), TestContext.Current.CancellationToken);

        Assert.Equal("applicant@example.com", application.Email.Value);
    }

    [Fact]
    public async Task Submit_WhenApplicationInProgress_ThrowsConflict()
    {
        var service = CreateService();
        await service.SubmitAsync(CreateInput(), TestContext.Current.CancellationToken);

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.SubmitAsync(CreateInput(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Submit_WhenAdditionalInfoRequested_UpdatesAndResubmits()
    {
        var service = CreateService();
        var application = await service.SubmitAsync(CreateInput(), TestContext.Current.CancellationToken);
        UseReviewer();
        await service.RequestMoreInformationAsync(application.Id, "Send a clearer copy.", TestContext.Current.CancellationToken);

        UseApplicant();
        var updated = await service.SubmitAsync(
            CreateInput(licenceNumber: "LIC-002", licenceType: "Regional advocate"),
            TestContext.Current.CancellationToken);

        Assert.Equal(application.Id, updated.Id);
        Assert.Equal(LawyerVerificationStatus.Submitted, updated.Status);
        Assert.Equal("LIC-002", updated.LicenceNumber);
        Assert.Equal("Regional advocate", updated.LicenceType);
        Assert.Null(updated.ReviewNotes);
        Assert.Equal("lawyer.licence-resubmitted", auditWriter.Actions.Last());
    }

    [Fact]
    public async Task Submit_WhenRejected_ThrowsConflict()
    {
        var service = CreateService();
        var application = await service.SubmitAsync(CreateInput(), TestContext.Current.CancellationToken);
        UseReviewer();
        await service.RejectAsync(application.Id, "Licence could not be verified.", TestContext.Current.CancellationToken);

        UseApplicant();
        await Assert.ThrowsAsync<ConflictException>(() =>
            service.SubmitAsync(CreateInput(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Submit_ExpiredLicence_ThrowsDomainException()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<DomainException>(() =>
            service.SubmitAsync(CreateInput(expiry: DateOnly.FromDateTime(now.UtcDateTime).AddDays(-1)), TestContext.Current.CancellationToken));

        Assert.Empty(applications.Items);
        Assert.Equal(UserRole.Public, profiles.Items.Single().Role);
    }

    [Fact]
    public async Task GetOwnApplication_ReturnsNullWhenNone()
    {
        var service = CreateService();

        var application = await service.GetOwnApplicationAsync(TestContext.Current.CancellationToken);

        Assert.Null(application);
    }

    [Fact]
    public async Task Approve_Submitted_PromotesApplicantToLawyer()
    {
        var service = CreateService();
        var application = await service.SubmitAsync(CreateInput(), TestContext.Current.CancellationToken);
        UseReviewer();

        var approved = await service.ApproveAsync(application.Id, TestContext.Current.CancellationToken);

        Assert.Equal(LawyerVerificationStatus.Approved, approved.Status);
        Assert.Equal(reviewerId, approved.ReviewerProfileId);
        Assert.Equal(now, approved.ReviewedAt);
        Assert.Equal(UserRole.Lawyer, profiles.Items.Single().Role);
        Assert.Equal("lawyer.licence-approved", auditWriter.Actions.Last());
    }

    [Fact]
    public async Task Reject_Submitted_ReturnsApplicantToPublic()
    {
        var service = CreateService();
        var application = await service.SubmitAsync(CreateInput(), TestContext.Current.CancellationToken);
        UseReviewer();

        var rejected = await service.RejectAsync(application.Id, " Licence expired. ", TestContext.Current.CancellationToken);

        Assert.Equal(LawyerVerificationStatus.Rejected, rejected.Status);
        Assert.Equal("Licence expired.", rejected.ReviewNotes);
        Assert.Equal(UserRole.Public, profiles.Items.Single().Role);
        Assert.Equal("lawyer.licence-rejected", auditWriter.Actions.Last());
    }

    [Fact]
    public async Task RequestInfo_Submitted_AsksForInformation()
    {
        var service = CreateService();
        var application = await service.SubmitAsync(CreateInput(), TestContext.Current.CancellationToken);
        UseReviewer();

        var requested = await service.RequestMoreInformationAsync(application.Id, "Send page 2.", TestContext.Current.CancellationToken);

        Assert.Equal(LawyerVerificationStatus.AdditionalInfoRequested, requested.Status);
        Assert.Equal("Send page 2.", requested.ReviewNotes);
        Assert.Equal("lawyer.licence-info-requested", auditWriter.Actions.Last());
    }

    [Fact]
    public async Task Approve_WhenAlreadyRejected_ThrowsDomainException()
    {
        var service = CreateService();
        var application = await service.SubmitAsync(CreateInput(), TestContext.Current.CancellationToken);
        UseReviewer();
        await service.RejectAsync(application.Id, "Not valid.", TestContext.Current.CancellationToken);

        await Assert.ThrowsAsync<DomainException>(() =>
            service.ApproveAsync(application.Id, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetAsync_MissingApplication_ThrowsNotFound()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.GetAsync(Guid.NewGuid(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task List_FiltersByStatusAndNormalizesPaging()
    {
        var service = CreateService();
        await service.SubmitAsync(CreateInput(), TestContext.Current.CancellationToken);

        var page = await service.ListAsync(
            LawyerVerificationStatus.Submitted,
            new PageRequest { Page = 0, PageSize = 500 },
            TestContext.Current.CancellationToken);

        Assert.Equal(1, page.TotalCount);
        Assert.Equal(1, page.Page);
        Assert.Equal(PageRequest.DefaultPageSize, page.PageSize);
        Assert.Single(page.Items);

        var empty = await service.ListAsync(
            LawyerVerificationStatus.Rejected,
            new PageRequest(),
            TestContext.Current.CancellationToken);
        Assert.Equal(0, empty.TotalCount);
    }

    private SubmitLicenceApplicationInput CreateInput(
        string licenceNumber = "LIC-001",
        string licenceType = "Federal advocate",
        string? email = "applicant@example.com",
        DateOnly? expiry = null) =>
        new(
            "Abebe Bikila",
            email,
            "0911000000",
            licenceNumber,
            licenceType,
            expiry ?? new DateOnly(2028, 12, 31));

    private void UseReviewer()
    {
        currentUser.UserId = reviewerId;
        currentUser.Email = "admin@example.com";
        currentUser.Role = "admin";
    }

    private void UseApplicant()
    {
        currentUser.UserId = applicantId;
        currentUser.Email = "applicant@example.com";
        currentUser.Role = "public";
    }

    private LawyerLicenceService CreateService()
    {
        var accounts = new UserAccountService(currentUser, profiles, auditWriter);
        return new LawyerLicenceService(currentUser, accounts, profiles, applications, auditWriter, new FixedClock(now));
    }

    private sealed class FixedClock(DateTimeOffset utcNow) : IClock
    {
        public DateTimeOffset UtcNow { get; } = utcNow;
    }

    private sealed class FakeCurrentUser : ICurrentUser
    {
        public Guid? UserId { get; set; }

        public bool IsAuthenticated => UserId is not null;

        public string? Email { get; set; }

        public string? DisplayName { get; set; }

        public string Role { get; set; } = "public";
    }

    private sealed class FakeProfileRepository : IUserProfileRepository
    {
        public List<UserProfile> Items { get; } = [];

        public Task<UserProfile?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.SingleOrDefault(profile => profile.Id == id));

        public Task AddAsync(UserProfile profile, CancellationToken cancellationToken = default)
        {
            Items.Add(profile);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<(IReadOnlyList<UserProfile> Items, int TotalCount)> ListAsync(int skip, int take, CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<UserProfile>, int)>((Items.Skip(skip).Take(take).ToList(), Items.Count));
    }

    private sealed class FakeLicenceRepository : ILawyerLicenceRepository
    {
        public List<LawyerLicenceApplication> Items { get; } = [];

        public int SaveCount { get; private set; }

        public Task<LawyerLicenceApplication?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.SingleOrDefault(application => application.Id == id));

        public Task<LawyerLicenceApplication?> FindLatestForApplicantAsync(
            Guid applicantProfileId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.LastOrDefault(application => application.ApplicantProfileId == applicantProfileId));

        public Task AddAsync(LawyerLicenceApplication application, CancellationToken cancellationToken = default)
        {
            Items.Add(application);
            return Task.CompletedTask;
        }

        public Task<(IReadOnlyList<LawyerLicenceApplication> Items, int TotalCount)> ListAsync(
            LawyerVerificationStatus? status,
            int skip,
            int take,
            CancellationToken cancellationToken = default)
        {
            var filtered = Items
                .Where(application => status is null || application.Status == status)
                .ToList();

            return Task.FromResult<(IReadOnlyList<LawyerLicenceApplication>, int)>(
                (filtered.Skip(skip).Take(take).ToList(), filtered.Count));
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveCount++;
            return Task.CompletedTask;
        }
    }

    private sealed class FakeAuditWriter : IAuditWriter
    {
        public List<string> Actions { get; } = [];

        public Task RecordAsync(
            string action,
            string? resourceType,
            string? resourceId,
            Guid? actorId,
            object? details = null,
            CancellationToken cancellationToken = default)
        {
            Actions.Add(action);
            return Task.CompletedTask;
        }
    }
}
