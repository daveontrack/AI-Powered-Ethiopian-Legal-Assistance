using EthiopianLegal.Application.Admin;
using EthiopianLegal.Application.Cases;
using EthiopianLegal.Application.Documents;
using EthiopianLegal.Application.Identity;
using EthiopianLegal.Application.Lawyers;
using EthiopianLegal.Application.Library;
using Microsoft.Extensions.DependencyInjection;

namespace EthiopianLegal.Application;

/// <summary>
/// Registers Application layer services. Business use cases are added here in later phases.
/// </summary>
public static class DependencyInjection
{
    /// <summary>Adds Application layer services to the container.</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddScoped<UserAccountService>();
        services.AddScoped<LawyerLicenceService>();
        services.AddScoped<LegalLibraryService>();
        services.AddScoped<CaseService>();
        services.AddScoped<DocumentService>();
        services.AddScoped<AdminUserService>();

        return services;
    }
}
