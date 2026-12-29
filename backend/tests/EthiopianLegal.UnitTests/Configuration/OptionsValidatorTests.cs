using EthiopianLegal.Infrastructure.Configuration;

namespace EthiopianLegal.UnitTests.Configuration;

public sealed class OptionsValidatorTests
{
    [Fact]
    public void DatabaseOptions_ValidValuesPass()
    {
        var result = new DatabaseOptionsValidator().Validate(null, new DatabaseOptions());

        Assert.True(result.Succeeded);
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(-1, 5)]
    [InlineData(30, -1)]
    public void DatabaseOptions_InvalidValuesFail(int commandTimeoutSeconds, int maxRetryCount)
    {
        var options = new DatabaseOptions
        {
            CommandTimeoutSeconds = commandTimeoutSeconds,
            MaxRetryCount = maxRetryCount,
        };

        var result = new DatabaseOptionsValidator().Validate(null, options);

        Assert.False(result.Succeeded);
        Assert.NotEmpty(result.Failures ?? []);
    }
}
