using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Application.Tasks;

public sealed class TaskService(ICurrentUser currentUser, ITaskRepository repo, IAuditWriter audit)
{
    private Guid RequireOwner() => currentUser.UserId ?? throw new DomainException("No user id.");
    public async Task<TaskItem> CreateAsync(string title, TaskPriority priority, DateTimeOffset? dueAt, Guid? caseId, string? description, CancellationToken ct = default)
    {
        var ownerId = RequireOwner();
        var task = TaskItem.Create(ownerId, title, priority, dueAt, caseId);
        task.UpdateDetails(title, description, priority, dueAt);
        await repo.AddAsync(task, ct);
        await repo.SaveChangesAsync(ct);
        await audit.RecordAsync("task.created", "task", task.Id.ToString(), currentUser.UserId, null, ct);
        return task;
    }
    public async Task<IReadOnlyList<TaskItem>> ListAsync(CancellationToken ct = default) => await repo.ListByOwnerAsync(RequireOwner(), ct);
    public async Task<TaskItem> GetAsync(Guid id, CancellationToken ct = default)
    {
        var task = await repo.FindAsync(id, ct) ?? throw new NotFoundException("Task", id);
        if (task.OwnerId != RequireOwner()) throw new NotFoundException("Task", id);
        return task;
    }
    public async Task UpdateAsync(Guid id, string? title, string? description, TaskPriority? priority, DateTimeOffset? dueAt, EthiopianLegal.Domain.Enums.TaskStatus? status, CancellationToken ct = default)
    {
        var task = await GetAsync(id, ct);
        task.UpdateDetails(title, description, priority, dueAt);
        if (status is not null) task.ChangeStatus(status.Value);
        await repo.SaveChangesAsync(ct);
    }
    public async Task AssignAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var task = await GetAsync(id, ct);
        task.Assign(userId);
        await repo.SaveChangesAsync(ct);
    }
    public async Task CompleteAsync(Guid id, CancellationToken ct = default)
    {
        var task = await GetAsync(id, ct);
        task.ChangeStatus(EthiopianLegal.Domain.Enums.TaskStatus.Completed);
        await repo.SaveChangesAsync(ct);
    }
}
