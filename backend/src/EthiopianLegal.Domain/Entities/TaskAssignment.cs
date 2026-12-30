using EthiopianLegal.Domain.Common;

namespace EthiopianLegal.Domain.Entities;

public sealed class TaskAssignment : Entity
{
    public Guid TaskItemId { get; set; }
    public Guid UserId { get; set; }
    public DateTimeOffset AssignedAt { get; set; } = DateTimeOffset.UtcNow;
    public TaskItem TaskItem { get; set; } = null!;
}
