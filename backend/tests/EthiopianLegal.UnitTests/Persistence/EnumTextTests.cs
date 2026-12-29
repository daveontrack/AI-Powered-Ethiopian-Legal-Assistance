using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Infrastructure.Persistence.Conversions;

namespace EthiopianLegal.UnitTests.Persistence;

public sealed class EnumTextTests
{
    [Theory]
    [InlineData("Open", "open")]
    [InlineData("InProgress", "in_progress")]
    [InlineData("SuperAdmin", "super_admin")]
    [InlineData("AdditionalInfoRequested", "additional_info_requested")]
    [InlineData("LawyerPending", "lawyer_pending")]
    public void ToSnakeCase_ConvertsPascalCase(string name, string expected)
    {
        Assert.Equal(expected, EnumText.ToSnakeCase(name));
    }

    [Fact]
    public void RoundTrip_KeepsEnumValue()
    {
        foreach (var status in Enum.GetValues<CaseStatus>())
        {
            Assert.Equal(status, EnumText.Parse<CaseStatus>(EnumText.ToStorage(status)));
        }

        foreach (var role in Enum.GetValues<UserRole>())
        {
            Assert.Equal(role, EnumText.Parse<UserRole>(EnumText.ToStorage(role)));
        }

        foreach (var area in Enum.GetValues<LegalArea>())
        {
            Assert.Equal(area, EnumText.Parse<LegalArea>(EnumText.ToStorage(area)));
        }
    }

    [Fact]
    public void Parse_RejectsUnknownValue()
    {
        Assert.Throws<InvalidOperationException>(() => EnumText.Parse<CaseStatus>("not_a_status"));
    }
}
