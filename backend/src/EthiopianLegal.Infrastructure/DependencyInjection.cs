using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Infrastructure.Auditing;
using EthiopianLegal.Infrastructure.Configuration;
using EthiopianLegal.Infrastructure.Persistence;
using EthiopianLegal.Infrastructure.Persistence.Interceptors;
using EthiopianLegal.Infrastructure.Persistence.Repositories;
using EthiopianLegal.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Npgsql;

namespace EthiopianLegal.Infrastructure;

/// <summary>
/// Registers Infrastructure services: PostgreSQL, EF Core and platform services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>Adds Infrastructure services to the container.</summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<AuditableEntityInterceptor>();

        services.AddSingleton<IValidateOptions<DatabaseOptions>, DatabaseOptionsValidator>();
        services.AddOptions<DatabaseOptions>()
            .Bind(configuration.GetSection(DatabaseOptions.SectionName))
            .ValidateOnStart();

        var connectionString = DatabaseConnection.Resolve(
            configuration.GetConnectionString(DatabaseConnection.DefaultConnectionName)
            ?? configuration[$"{DatabaseOptions.SectionName}:ConnectionString"]);

        // One pooled data source for the whole application.
        services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));

        services.AddDbContext<LegalAssistanceDbContext>((provider, options) =>
        {
            var databaseOptions = provider.GetRequiredService<IOptions<DatabaseOptions>>().Value;

            options.UseNpgsql(
                provider.GetRequiredService<NpgsqlDataSource>(),
                npgsql =>
                {
                    npgsql.CommandTimeout(databaseOptions.CommandTimeoutSeconds);
                    npgsql.MigrationsHistoryTable("__ef_migrations_history", LegalAssistanceDbContext.Schema);
                    if (databaseOptions.MaxRetryCount > 0)
                    {
                        npgsql.EnableRetryOnFailure(
                            databaseOptions.MaxRetryCount,
                            TimeSpan.FromSeconds(5),
                            errorCodesToAdd: null);
                    }
                });

            options.AddInterceptors(provider.GetRequiredService<AuditableEntityInterceptor>());
        });

        services.AddScoped<IUserProfileRepository, UserProfileRepository>();
        services.AddScoped<ILawyerLicenceRepository, LawyerLicenceRepository>();
        services.AddScoped<ILegalLibraryRepository, LegalLibraryRepository>();
        services.AddScoped<ICaseRepository, CaseRepository>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IEvidenceRepository, EvidenceRepository>();
        services.AddScoped<IResearchRepository, ResearchRepository>();
        services.AddScoped<IDraftingRepository, DraftingRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<IContactRepository, ContactRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<ISystemConfigurationRepository, SystemConfigurationRepository>();
        services.AddScoped<IAuditWriter, AuditWriter>();

        services.AddHealthChecks()
            .AddCheck<DatabaseHealthCheck>(
                name: "database",
                failureStatus: HealthStatus.Unhealthy,
                tags: ["ready"],
                timeout: TimeSpan.FromSeconds(5));

        return services;
    }
}
