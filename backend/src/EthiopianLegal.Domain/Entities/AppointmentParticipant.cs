using EthiopianLegal.Domain.Common;

namespace EthiopianLegal.Domain.Entities;

public sealed class AppointmentParticipant : Entity
{
    public Guid AppointmentId { get; set; }
    public Guid UserId { get; set; }
    public string Role { get; set; } = string.Empty;
    public Appointment Appointment { get; set; } = null!;
}
