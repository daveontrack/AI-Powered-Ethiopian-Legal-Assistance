using System.Net;
using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.IntegrationTests.TestSupport;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace EthiopianLegal.IntegrationTests;

public sealed class ExceptionHandlingTests
{
    private const string UnmatchedPath = "/api/v1/never-routed";

    [Fact]
    public async Task UnexpectedException_Returns500ProblemDetailsWithoutInternals()
    {
        using var client = CreateThrowingClient(new InvalidOperationException("secret internal detail"));

        var response = await client.GetAsync(UnmatchedPath, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.DoesNotContain("secret internal detail", body, StringComparison.Ordinal);
        Assert.DoesNotContain("InvalidOperationException", body, StringComparison.Ordinal);
        Assert.DoesNotContain("   at ", body, StringComparison.Ordinal);
        Assert.Contains("\"status\":500", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ValidationException_Returns422WithFieldErrors()
    {
        using var client = CreateThrowingClient(new ValidationException("email", "Email is not valid."));

        var response = await client.GetAsync(UnmatchedPath, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("\"email\"", body, StringComparison.Ordinal);
        Assert.Contains("Email is not valid.", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task DomainException_Returns400WithoutStackTrace()
    {
        using var client = CreateThrowingClient(new DomainException("Case cannot be closed."));

        var response = await client.GetAsync(UnmatchedPath, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("Case cannot be closed.", body, StringComparison.Ordinal);
        Assert.DoesNotContain("DomainException", body, StringComparison.Ordinal);
    }

    private static HttpClient CreateThrowingClient(Exception exception)
    {
        var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.ConfigureServices(services =>
                services.AddSingleton<IStartupFilter>(new ThrowingStartupFilter(exception))));

        return factory.CreateClient();
    }
}
