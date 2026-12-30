using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Domain.Entities;

public sealed class TaskItem : Entity
{
    private TaskItem() { }
    private TaskItem(Guid ownerId, string title, TaskPriority priority, DateTimeOffset? dueAt)
    {
        OwnerId = ownerId;
        Title = title;
        Priority = priority;
        DueAt = dueAt;
        Status = EthiopianLegal.Domain.Enums.TaskStatus.Open;
    }
    public Guid OwnerId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public TaskPriority Priority { get; private set; }
    public EthiopianLegal.Domain.Enums.TaskStatus Status { get; private set; }
    public DateTimeOffset? DueAt { get; private set; }
    public Guid? CaseId { get; private set; }
    public List<TaskAssignment> Assignments { get; private set; } = [];
    public List<TaskActivity> Activities { get; private set; } = [];

    public static TaskItem Create(Guid ownerId, string title, TaskPriority priority = TaskPriority.Medium, DateTimeOffset? dueAt = null, Guid? caseId = null)
    {
        if (ownerId == Guid.Empty) throw new DomainException("A task needs an owner.");
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("A task title is required.");
        var task = new TaskItem(ownerId, title.Trim(), priority, dueAt);
        task.CaseId = caseId;
        return task;
    }
    public void UpdateDetails(string? title, string? description, TaskPriority? priority, DateTimeOffset? dueAt)
    {
        if (title is not null)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new DomainException("A task title is required.");
            Title = title.Trim();
        }
        Description = description?.Trim();
        if (priority is not null) Priority = priority.Value;
        if (dueAt is not null) DueAt = dueAt;
    }
    public void ChangeStatus(EthiopianLegal.Domain.Enums.TaskStatus status) => Status = status;
    public void Assign(Guid userId)
    {
        if (userId == Guid.Empty) throw new DomainException("An assignee is required.");
        if (Assignments.Any(a => a.UserId == userId)) return;
        Assignments.Add(new TaskAssignment { TaskItemId = Id, UserId = userId, AssignedAt = DateTimeOffset.UtcNow });
    }
}
