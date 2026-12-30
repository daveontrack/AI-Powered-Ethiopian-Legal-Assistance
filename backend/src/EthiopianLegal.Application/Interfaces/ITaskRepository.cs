using EthiopianLegal.Domain.Entities;

namespace EthiopianLegal.Application.Interfaces;

public interface ITaskRepository
{
    Task<TaskItem?> FindAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(TaskItem task, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskItem>> ListByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
