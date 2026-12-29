using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

namespace EthiopianLegal.Infrastructure.Logging;

/// <summary>
/// Registers Serilog as the logging provider. Sinks and levels come from the
/// <c>Serilog</c> configuration section (appsettings or environment variables).
/// </summary>
public static class StructuredLogging
{
    /// <summary>Adds structured logging with request correlation support.</summary>
    public static IServiceCollection AddStructuredLogging(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        return services.AddSerilog((serviceProvider, loggerConfiguration) => loggerConfiguration
            .ReadFrom.Configuration(configuration)
            .ReadFrom.Services(serviceProvider)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName());
    }
}
