using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Application.Appointments;

public sealed class AppointmentService(ICurrentUser currentUser, IAppointmentRepository repo, IAuditWriter audit)
{
    private Guid RequireUser() => currentUser.UserId ?? throw new DomainException("No user id.");
    public async Task<Appointment> RequestAsync(Guid lawyerId, DateTimeOffset startAt, DateTimeOffset endAt, string timeZone, string? reason, CancellationToken ct = default)
    {
        var clientId = RequireUser();
        if (await repo.HasConflictAsync(lawyerId, startAt, endAt, null, ct)) throw new ConflictException("Appointment conflict.");
        var appointment = Appointment.Create(lawyerId, clientId, startAt, endAt, timeZone, reason);
        await repo.AddAsync(appointment, ct);
        await repo.SaveChangesAsync(ct);
        await audit.RecordAsync("appointment.requested", "appointment", appointment.Id.ToString(), currentUser.UserId, null, ct);
        return appointment;
    }
    public async Task<IReadOnlyList<Appointment>> ListAsync(CancellationToken ct = default) => await repo.ListByUserAsync(RequireUser(), ct);
    public async Task<Appointment> GetAsync(Guid id, CancellationToken ct = default)
    {
        var appt = await repo.FindAsync(id, ct) ?? throw new NotFoundException("Appointment", id);
        if (appt.LawyerId != RequireUser() && appt.ClientId != RequireUser()) throw new NotFoundException("Appointment", id);
        return appt;
    }
    public async Task AcceptAsync(Guid id, CancellationToken ct = default)
    {
        var appt = await GetAsync(id, ct);
        appt.Accept();
        await repo.SaveChangesAsync(ct);
    }
    public async Task RejectAsync(Guid id, CancellationToken ct = default)
    {
        var appt = await GetAsync(id, ct);
        appt.Reject();
        await repo.SaveChangesAsync(ct);
    }
    public async Task CancelAsync(Guid id, string reason, CancellationToken ct = default)
    {
        var appt = await GetAsync(id, ct);
        appt.Cancel(reason);
        await repo.SaveChangesAsync(ct);
    }
    public async Task CompleteAsync(Guid id, CancellationToken ct = default)
    {
        var appt = await GetAsync(id, ct);
        appt.Complete();
        await repo.SaveChangesAsync(ct);
    }
    public async Task RescheduleAsync(Guid id, DateTimeOffset startAt, DateTimeOffset endAt, string timeZone, CancellationToken ct = default)
    {
        var appt = await GetAsync(id, ct);
        if (await repo.HasConflictAsync(appt.LawyerId, startAt, endAt, id, ct)) throw new ConflictException("Appointment conflict.");
        appt.Reschedule(startAt, endAt, timeZone);
        await repo.SaveChangesAsync(ct);
    }
    public async Task AddAvailabilityAsync(Guid lawyerId, DateTimeOffset startAt, DateTimeOffset endAt, string timeZone, CancellationToken ct = default)
    {
        var slot = new AvailabilitySlot { LawyerId = lawyerId, StartAt = startAt, EndAt = endAt, TimeZone = timeZone };
        await repo.AddSlotAsync(slot, ct);
        await repo.SaveChangesAsync(ct);
    }
    public async Task<IReadOnlyList<AvailabilitySlot>> ListAvailabilityAsync(Guid lawyerId, CancellationToken ct = default) => await repo.ListSlotsByLawyerAsync(lawyerId, ct);
}
