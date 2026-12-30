using EthiopianLegal.Application.Identity;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Domain.ValueObjects;

namespace EthiopianLegal.UnitTests.Identity;

public sealed class UserAccountServiceTests
{
    private readonly Guid userId = Guid.NewGuid();
    private readonly FakeCurrentUser currentUser = new();
    private readonly FakeProfileRepository repository = new();
    private readonly FakeAuditWriter auditWriter = new();

    [Fact]
    public async Task GetOrCreate_CreatesProfileWithTokenRoleAndAudit()
    {
        currentUser.UserId = userId;
        currentUser.Email = "New.User@Example.com";
        currentUser.DisplayName = "  New User  ";
        currentUser.Role = "lawyer_pending";
        var service = CreateService();

        var profile = await service.GetOrCreateProfileAsync(TestContext.Current.CancellationToken);

        Assert.Equal(userId, profile.Id);
        Assert.Equal("new.user@example.com", profile.Email.Value);
        Assert.Equal("New User", profile.DisplayName.Value);
        Assert.Equal(UserRole.LawyerPending, profile.Role);
        Assert.Equal(UserAccountStatus.Active, profile.Status);
        Assert.Equal(1, repository.AddCount);
        Assert.Equal(1, repository.SaveCount);
        Assert.Equal("identity.profile-created", auditWriter.Records.Single().Action);
        Assert.Equal(userId, auditWriter.Records.Single().ActorId);
    }

    [Fact]
    public async Task GetOrCreate_UsesEmailLocalPartWhenDisplayNameIsMissing()
    {
        currentUser.UserId = userId;
        currentUser.Email = "abebe.bikila@example.com";
        currentUser.Role = "public";
        var service = CreateService();

        var profile = await service.GetOrCreateProfileAsync(TestContext.Current.CancellationToken);

        Assert.Equal("abebe.bikila", profile.DisplayName.Value);
    }

    [Fact]
    public async Task GetOrCreate_UnknownRoleFallsBackToPublic()
    {
        currentUser.UserId = userId;
        currentUser.Email = "user@example.com";
        currentUser.Role = "super_root";
        var service = CreateService();

        var profile = await service.GetOrCreateProfileAsync(TestContext.Current.CancellationToken);

        Assert.Equal(UserRole.Public, profile.Role);
    }

    [Fact]
    public async Task GetOrCreate_RequiresUserId()
    {
        currentUser.Email = "user@example.com";
        var service = CreateService();

        await Assert.ThrowsAsync<DomainException>(() => service.GetOrCreateProfileAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetOrCreate_RequiresEmail()
    {
        currentUser.UserId = userId;
        var service = CreateService();

        await Assert.ThrowsAsync<DomainException>(() => service.GetOrCreateProfileAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetOrCreate_SyncsRoleWhenTokenRoleChanges()
    {
        var existing = CreateProfile(UserRole.Public);
        repository.Items.Add(existing);
        currentUser.UserId = userId;
        currentUser.Email = existing.Email.Value;
        currentUser.Role = "lawyer";
        var service = CreateService();

        var profile = await service.GetOrCreateProfileAsync(TestContext.Current.CancellationToken);

        Assert.Equal(UserRole.Lawyer, profile.Role);
        Assert.Equal(0, repository.AddCount);
        Assert.Equal(1, repository.SaveCount);
        Assert.Equal("identity.role-synced", auditWriter.Records.Single().Action);
    }

    [Fact]
    public async Task GetOrCreate_DoesNotSaveWhenRoleIsUnchanged()
    {
        var existing = CreateProfile(UserRole.Lawyer);
        repository.Items.Add(existing);
        currentUser.UserId = userId;
        currentUser.Email = existing.Email.Value;
        currentUser.Role = "lawyer";
        var service = CreateService();

        var profile = await service.GetOrCreateProfileAsync(TestContext.Current.CancellationToken);

        Assert.Same(existing, profile);
        Assert.Equal(0, repository.SaveCount);
        Assert.Empty(auditWriter.Records);
    }

    [Theory]
    [InlineData(UserRole.Public, "lawyer_pending", UserRole.LawyerPending)]
    [InlineData(UserRole.LawyerPending, "lawyer", UserRole.Lawyer)]
    [InlineData(UserRole.LawyerPending, "public", UserRole.LawyerPending)]
    [InlineData(UserRole.Lawyer, "public", UserRole.Lawyer)]
    [InlineData(UserRole.Lawyer, "lawyer_pending", UserRole.Lawyer)]
    [InlineData(UserRole.Admin, "super_admin", UserRole.SuperAdmin)]
    [InlineData(UserRole.Admin, "public", UserRole.Public)]
    [InlineData(UserRole.Lawyer, "admin", UserRole.Admin)]
    public async Task GetOrCreate_ResolvesRoleFromTokenAndPlatformLifecycle(
        UserRole currentRole,
        string tokenRole,
        UserRole expectedRole)
    {
        var existing = CreateProfile(currentRole);
        repository.Items.Add(existing);
        currentUser.UserId = userId;
        currentUser.Email = existing.Email.Value;
        currentUser.Role = tokenRole;
        var service = CreateService();

        var profile = await service.GetOrCreateProfileAsync(TestContext.Current.CancellationToken);

        Assert.Equal(expectedRole, profile.Role);
    }

    [Fact]
    public async Task UpdateOwnProfile_ChangesNameAndPhoneAndRecordsAudit()
    {
        repository.Items.Add(CreateProfile(UserRole.Public));
        currentUser.UserId = userId;
        currentUser.Email = "user@example.com";
        currentUser.Role = "public";
        var service = CreateService();

        var profile = await service.UpdateOwnProfileAsync(
            "  Updated Name ",
            " 0911000000 ",
            TestContext.Current.CancellationToken);

        Assert.Equal("Updated Name", profile.DisplayName.Value);
        Assert.Equal("0911000000", profile.PhoneNumber);
        Assert.Equal("identity.profile-updated", auditWriter.Records.Last().Action);
    }

    [Fact]
    public async Task UpdateOwnProfile_InvalidNameThrowsAndDoesNotSave()
    {
        repository.Items.Add(CreateProfile(UserRole.Public));
        currentUser.UserId = userId;
        currentUser.Email = "user@example.com";
        currentUser.Role = "public";
        var service = CreateService();

        await Assert.ThrowsAsync<DomainException>(() =>
            service.UpdateOwnProfileAsync(" ", null, TestContext.Current.CancellationToken));

        Assert.Equal(0, repository.SaveCount);
        Assert.Empty(auditWriter.Records);
    }

    private UserProfile CreateProfile(UserRole role) =>
        UserProfile.Register(userId, PersonName.Create("User"), EmailAddress.Create("user@example.com"), role);

    private UserAccountService CreateService() => new(currentUser, repository, auditWriter);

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

        public int AddCount { get; private set; }

        public int SaveCount { get; private set; }

        public Task<UserProfile?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.SingleOrDefault(profile => profile.Id == id));

        public Task AddAsync(UserProfile profile, CancellationToken cancellationToken = default)
        {
            Items.Add(profile);
            AddCount++;
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveCount++;
            return Task.CompletedTask;
        }

        public Task<(IReadOnlyList<UserProfile> Items, int TotalCount)> ListAsync(int skip, int take, CancellationToken cancellationToken = default) =>
            Task.FromResult<(IReadOnlyList<UserProfile>, int)>((Items.Skip(skip).Take(take).ToList(), Items.Count));
    }

    private sealed class FakeAuditWriter : IAuditWriter
    {
        public List<(string Action, Guid? ActorId)> Records { get; } = [];

        public Task RecordAsync(
            string action,
            string? resourceType,
            string? resourceId,
            Guid? actorId,
            object? details = null,
            CancellationToken cancellationToken = default)
        {
            Records.Add((action, actorId));
            return Task.CompletedTask;
        }
    }
}
