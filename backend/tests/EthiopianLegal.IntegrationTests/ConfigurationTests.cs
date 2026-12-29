using EthiopianLegal.API.Configuration;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Infrastructure;
using EthiopianLegal.Infrastructure.Configuration;
using EthiopianLegal.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace EthiopianLegal.IntegrationTests;

public sealed class ConfigurationTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public void Container_RegistersInfrastructureServices()
    {
        using var scope = factory.Services.CreateScope();
        var provider = scope.ServiceProvider;

        Assert.NotNull(provider.GetRequiredService<LegalAssistanceDbContext>());
        Assert.NotNull(provider.GetRequiredService<IClock>());
        Assert.NotNull(provider.GetRequiredService<ICurrentUser>());
        Assert.NotNull(provider.GetRequiredService<IOptions<DatabaseOptions>>().Value);
        Assert.NotEmpty(provider.GetRequiredService<IOptions<FrontendOptions>>().Value.AllowedOrigins);
        Assert.NotNull(provider.GetRequiredService<IOptions<RateLimitingOptions>>().Value);
    }

    [Fact]
    public void InvalidDatabaseOptions_StopStartup()
    {
        using var broken = factory.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string?> { ["Database:CommandTimeoutSeconds"] = "0" })));

        var exception = Assert.Throws<OptionsValidationException>(() => broken.CreateClient());

        Assert.Contains("CommandTimeoutSeconds", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void MissingFrontendOrigins_StopStartup()
    {
        using var broken = factory.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string?> { ["Frontend:AllowedOrigins:0"] = string.Empty })));

        var exception = Assert.Throws<OptionsValidationException>(() => broken.CreateClient());

        Assert.Contains("AllowedOrigins", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void FrontendOptions_ReadCommaSeparatedValueAndIndexedValues()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Frontend:AllowedOrigins"] = "http://localhost:3000, https://legal.example.com",
                ["Frontend:AllowedOrigins:0"] = "http://localhost:3000",
            })
            .Build();

        var origins = FrontendOptions.Resolve(configuration);

        Assert.Equal(2, origins.Length);
        Assert.Contains("http://localhost:3000", origins);
        Assert.Contains("https://legal.example.com", origins);
    }
}
