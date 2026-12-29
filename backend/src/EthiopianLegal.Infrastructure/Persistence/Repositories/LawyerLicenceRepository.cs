using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EthiopianLegal.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="ILawyerLicenceRepository"/>.
/// </summary>
public sealed class LawyerLicenceRepository(LegalAssistanceDbContext context) : ILawyerLicenceRepository
{
    public async Task<LawyerLicenceApplication?> FindAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.LawyerLicenceApplications.FindAsync([id], cancellationToken);

    public async Task<LawyerLicenceApplication?> FindLatestForApplicantAsync(
        Guid applicantProfileId,
        CancellationToken cancellationToken = default) =>
        await context.LawyerLicenceApplications
            .Where(application => application.ApplicantProfileId == applicantProfileId)
            .OrderByDescending(application => application.CreatedAt)
            .ThenByDescending(application => application.SubmittedAt)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddAsync(LawyerLicenceApplication application, CancellationToken cancellationToken = default) =>
        await context.LawyerLicenceApplications.AddAsync(application, cancellationToken);

    public async Task<(IReadOnlyList<LawyerLicenceApplication> Items, int TotalCount)> ListAsync(
        LawyerVerificationStatus? status,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        IQueryable<LawyerLicenceApplication> query = context.LawyerLicenceApplications.AsNoTracking();

        if (status is not null)
        {
            query = query.Where(application => application.Status == status);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(application => application.CreatedAt)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
        })
        {
            throw new ConflictException("The licence number is already registered.");
        }
    }
}
