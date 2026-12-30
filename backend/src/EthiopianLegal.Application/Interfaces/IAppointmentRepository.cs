using EthiopianLegal.Domain.Entities;

namespace EthiopianLegal.Application.Interfaces;

public interface IAppointmentRepository
{
    Task<Appointment?> FindAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Appointment appointment, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Appointment>> ListByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> HasConflictAsync(Guid lawyerId, DateTimeOffset startAt, DateTimeOffset endAt, Guid? excludeId, CancellationToken cancellationToken = default);
    Task AddSlotAsync(AvailabilitySlot slot, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AvailabilitySlot>> ListSlotsByLawyerAsync(Guid lawyerId, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
