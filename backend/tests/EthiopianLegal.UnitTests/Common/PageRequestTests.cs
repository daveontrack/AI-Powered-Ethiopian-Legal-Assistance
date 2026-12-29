using EthiopianLegal.Application.Common.Models;

namespace EthiopianLegal.UnitTests.Common;

public sealed class PageRequestTests
{
    [Theory]
    [InlineData(0, 0, 1, PageRequest.DefaultPageSize)]
    [InlineData(2, 50, 2, 50)]
    [InlineData(3, 1000, 3, PageRequest.DefaultPageSize)]
    public void Normalize_ClampsValues(int page, int pageSize, int expectedPage, int expectedPageSize)
    {
        var request = new PageRequest { Page = page, PageSize = pageSize };

        var (actualPage, actualPageSize) = request.Normalize();

        Assert.Equal(expectedPage, actualPage);
        Assert.Equal(expectedPageSize, actualPageSize);
    }

    [Fact]
    public void Skip_UsesNormalizedValues()
    {
        var request = new PageRequest { Page = 3, PageSize = 20 };

        Assert.Equal(40, request.Skip);
    }
}
