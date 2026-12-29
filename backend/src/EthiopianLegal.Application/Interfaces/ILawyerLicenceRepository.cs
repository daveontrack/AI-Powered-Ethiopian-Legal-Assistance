using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Application.Interfaces;

/// <summary>
/// Stores lawyer licence applications. Implemented in Infrastructure with EF Core.
/// </summary>
public interface ILawyerLicenceRepository
{
    /// <summary>Finds an application by identifier.</summary>
    Task<LawyerLicenceApplication?> FindAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Returns the most recent application of an applicant, or <c>null</c>.</summary>
    Task<LawyerLicenceApplication?> FindLatestForApplicantAsync(Guid applicantProfileId, CancellationToken cancellationToken = default);

    /// <summary>Adds a new application to the store.</summary>
    Task AddAsync(LawyerLicenceApplication application, CancellationToken cancellationToken = default);

    /// <summary>Returns one page of applications, newest first, optionally filtered by status.</summary>
    Task<(IReadOnlyList<LawyerLicenceApplication> Items, int TotalCount)> ListAsync(
        LawyerVerificationStatus? status,
        int skip,
        int take,
        CancellationToken cancellationToken = default);

    /// <summary>Saves pending changes.</summary>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
