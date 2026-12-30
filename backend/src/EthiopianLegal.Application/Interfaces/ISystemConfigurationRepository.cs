using EthiopianLegal.Domain.Entities;

namespace EthiopianLegal.Application.Interfaces;

public interface ISystemConfigurationRepository
{
    Task<SystemConfiguration?> FindAsync(Guid id, CancellationToken cancellationToken = default);
    Task<SystemConfiguration?> FindByKeyAsync(string key, CancellationToken cancellationToken = default);
    Task AddAsync(SystemConfiguration config, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SystemConfiguration>> ListAsync(CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
