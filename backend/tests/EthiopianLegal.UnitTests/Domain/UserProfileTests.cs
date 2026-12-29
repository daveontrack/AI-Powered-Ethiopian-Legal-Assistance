using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Domain.ValueObjects;

namespace EthiopianLegal.UnitTests.Domain;

public sealed class UserProfileTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Register_StartsActive()
    {
        var profile = CreateProfile();

        Assert.Equal(UserAccountStatus.Active, profile.Status);
        Assert.Equal(UserRole.Public, profile.Role);
        Assert.Null(profile.SuspendedAt);
    }

    [Fact]
    public void Register_RequiresAuthIdentifier()
    {
        Assert.Throws<DomainException>(() =>
            UserProfile.Register(Guid.Empty, PersonName.Create("Abebe"), EmailAddress.Create("abebe@example.com"), UserRole.Public));
    }

    [Fact]
    public void Suspend_RequiresReason()
    {
        var profile = CreateProfile();

        Assert.Throws<DomainException>(() => profile.Suspend(Now, " "));
        Assert.Equal(UserAccountStatus.Active, profile.Status);
    }

    [Fact]
    public void Suspend_ThenReactivate_ClearsReason()
    {
        var profile = CreateProfile();

        profile.Suspend(Now, "Abuse report");
        Assert.Equal(UserAccountStatus.Suspended, profile.Status);
        Assert.Equal("Abuse report", profile.SuspensionReason);

        profile.Reactivate();
        Assert.Equal(UserAccountStatus.Active, profile.Status);
        Assert.Null(profile.SuspensionReason);
        Assert.Null(profile.SuspendedAt);
    }

    [Fact]
    public void SuspendedProfile_CannotBeReactivatedTwiceWithExpiredReason()
    {
        var profile = CreateProfile();
        profile.Suspend(Now, "Abuse report");

        Assert.Throws<DomainException>(() => profile.Suspend(Now.AddDays(1), " "));
    }

    [Fact]
    public void UpdateContact_RejectsLongPhone()
    {
        var profile = CreateProfile();

        Assert.Throws<DomainException>(() => profile.UpdateContact(new string('9', 40)));
    }

    private static UserProfile CreateProfile() =>
        UserProfile.Register(Guid.NewGuid(), PersonName.Create("Abebe Bikila"), EmailAddress.Create("abebe@example.com"), UserRole.Public);
}
