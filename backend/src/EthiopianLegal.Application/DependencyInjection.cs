using EthiopianLegal.Application.Admin;
using EthiopianLegal.Application.Appointments;
using EthiopianLegal.Application.Cases;
using EthiopianLegal.Application.Contacts;
using EthiopianLegal.Application.Documents;
using EthiopianLegal.Application.Drafting;
using EthiopianLegal.Application.Evidence;
using EthiopianLegal.Application.Identity;
using EthiopianLegal.Application.Notifications;
using EthiopianLegal.Application.Research;
using EthiopianLegal.Application.Tasks;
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
        services.AddScoped<EvidenceService>();
        services.AddScoped<ResearchService>();
        services.AddScoped<DraftingService>();
        services.AddScoped<AppointmentService>();
        services.AddScoped<TaskService>();
        services.AddScoped<ContactService>();
        services.AddScoped<NotificationService>();
        services.AddScoped<AdminService>();

        return services;
    }
}
