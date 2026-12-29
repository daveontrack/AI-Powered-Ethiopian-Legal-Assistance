using System.Net;
using System.Net.Http.Json;
using EthiopianLegal.IntegrationTests.TestSupport;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace EthiopianLegal.IntegrationTests;

public sealed class ValidationTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task InvalidBody_Returns422ProblemDetails()
    {
        using var host = factory.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services =>
                services.AddControllers()
                    .AddApplicationPart(typeof(ValidationProbeController).Assembly)));
        using var client = host.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/v1/test/validation",
            new { },
            TestContext.Current.CancellationToken);

        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("\"errors\"", body, StringComparison.Ordinal);
    }
}
