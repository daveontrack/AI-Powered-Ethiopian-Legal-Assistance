using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Domain.Entities;

public sealed class Appointment : Entity
{
    private Appointment() { }
    private Appointment(Guid lawyerId, Guid clientId, DateTimeOffset startAt, DateTimeOffset endAt, string timeZone, string? reason)
    {
        LawyerId = lawyerId;
        ClientId = clientId;
        StartAt = startAt;
        EndAt = endAt;
        TimeZone = timeZone;
        Reason = reason;
        Status = AppointmentStatus.Requested;
    }
    public Guid LawyerId { get; private set; }
    public Guid ClientId { get; private set; }
    public Guid? AvailabilitySlotId { get; private set; }
    public DateTimeOffset StartAt { get; private set; }
    public DateTimeOffset EndAt { get; private set; }
    public string TimeZone { get; private set; } = "UTC";
    public AppointmentStatus Status { get; private set; }
    public string? Reason { get; private set; }
    public string? CancellationReason { get; private set; }
    public List<AppointmentParticipant> Participants { get; private set; } = [];

    public static Appointment Create(Guid lawyerId, Guid clientId, DateTimeOffset startAt, DateTimeOffset endAt, string timeZone, string? reason = null)
    {
        if (lawyerId == Guid.Empty || clientId == Guid.Empty) throw new DomainException("An appointment needs both participants.");
        if (endAt <= startAt) throw new DomainException("End time must be after start time.");
        if (string.IsNullOrWhiteSpace(timeZone)) throw new DomainException("A time zone is required.");
        return new Appointment(lawyerId, clientId, startAt, endAt, timeZone.Trim(), reason?.Trim());
    }
    public void Accept() { if (Status != AppointmentStatus.Requested) throw new DomainException("Only requested appointments can be accepted."); Status = AppointmentStatus.Accepted; }
    public void Reject() { if (Status != AppointmentStatus.Requested) throw new DomainException("Only requested appointments can be rejected."); Status = AppointmentStatus.Rejected; }
    public void Cancel(string reason) { if (Status is AppointmentStatus.Completed or AppointmentStatus.Cancelled) throw new DomainException("This appointment cannot be cancelled."); CancellationReason = reason?.Trim(); Status = AppointmentStatus.Cancelled; }
    public void Complete() { if (Status != AppointmentStatus.Accepted) throw new DomainException("Only accepted appointments can be completed."); Status = AppointmentStatus.Completed; }
    public void Reschedule(DateTimeOffset startAt, DateTimeOffset endAt, string timeZone) { if (Status is AppointmentStatus.Completed or AppointmentStatus.Cancelled) throw new DomainException("This appointment cannot be rescheduled."); StartAt = startAt; EndAt = endAt; TimeZone = timeZone; Status = AppointmentStatus.Rescheduled; }
    public void SetSlot(Guid slotId) => AvailabilitySlotId = slotId;
}
