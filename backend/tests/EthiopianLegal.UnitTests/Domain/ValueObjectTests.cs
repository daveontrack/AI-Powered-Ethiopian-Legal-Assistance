using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.ValueObjects;

namespace EthiopianLegal.UnitTests.Domain;

public sealed class ValueObjectTests
{
    [Fact]
    public void PersonName_TrimsAndKeepsValue()
    {
        var name = PersonName.Create("  Abebe Bikila  ");

        Assert.Equal("Abebe Bikila", name.Value);
        Assert.Equal("Abebe Bikila", name.ToString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void PersonName_RejectsEmpty(string? value)
    {
        Assert.Throws<DomainException>(() => PersonName.Create(value));
    }

    [Fact]
    public void PersonName_RejectsLongValue()
    {
        var tooLong = new string('a', PersonName.MaxLength + 1);

        Assert.Throws<DomainException>(() => PersonName.Create(tooLong));
    }

    [Fact]
    public void PersonName_ComparesByValue()
    {
        Assert.Equal(PersonName.Create("Abebe"), PersonName.Create("Abebe"));
        Assert.NotEqual(PersonName.Create("Abebe"), PersonName.Create("Kebede"));
    }

    [Fact]
    public void EmailAddress_NormalisesCaseAndSpaces()
    {
        var email = EmailAddress.Create("  Abebe.Bikila@Example.COM ");

        Assert.Equal("abebe.bikila@example.com", email.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    [InlineData("two@@example.com")]
    [InlineData("user@")]
    public void EmailAddress_RejectsInvalid(string value)
    {
        Assert.Throws<DomainException>(() => EmailAddress.Create(value));
    }

    [Fact]
    public void EmailAddress_RejectsLongValue()
    {
        var local = new string('a', EmailAddress.MaxLength);
        var tooLong = $"{local}@example.com";

        Assert.Throws<DomainException>(() => EmailAddress.Create(tooLong));
    }
}
