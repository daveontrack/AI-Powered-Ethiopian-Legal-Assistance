using EthiopianLegal.Infrastructure.Persistence;
using EthiopianLegal.Infrastructure.Persistence.Interceptors;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace EthiopianLegal.IntegrationTests.TestSupport;

/// <summary>
/// Test host with the test authentication scheme and an in-memory database.
/// It registers the protected probe controller used by the identity tests.
/// </summary>
public sealed class IdentityApiFactory : WebApplicationFactory<Program>
{
    private readonly string databaseName = $"identity-{Guid.NewGuid():N}";
    private readonly InMemoryDatabaseRoot databaseRoot = new();

    public HttpClient CreateUserClient(
        Guid userId,
        string? email = "user@example.com",
        string role = "public",
        string? name = null)
    {
        var client = CreateClient();

        client.DefaultRequestHeaders.Add(TestAuthHandler.SubjectHeader, userId.ToString());
        if (email is not null)
        {
            client.DefaultRequestHeaders.Add(TestAuthHandler.EmailHeader, email);
        }

        client.DefaultRequestHeaders.Add(TestAuthHandler.RoleHeader, role);
        if (name is not null)
        {
            client.DefaultRequestHeaders.Add(TestAuthHandler.NameHeader, name);
        }

        return client;
    }

    public async Task<T> WithDbContextAsync<T>(Func<LegalAssistanceDbContext, Task<T>> action)
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<LegalAssistanceDbContext>();
        return await action(context);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<LegalAssistanceDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<LegalAssistanceDbContext>>();
            services.RemoveAll<LegalAssistanceDbContext>();

            services.AddDbContext<LegalAssistanceDbContext>((provider, options) =>
                options.UseInMemoryDatabase(databaseName, databaseRoot)
                    .AddInterceptors(provider.GetRequiredService<AuditableEntityInterceptor>()));

            services.AddControllers()
                .AddApplicationPart(typeof(ProtectedProbeController).Assembly);

            services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = TestAuthHandler.SchemeName;
                    options.DefaultChallengeScheme = TestAuthHandler.SchemeName;
                    options.DefaultForbidScheme = TestAuthHandler.SchemeName;
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, _ => { });
        });
    }
}
