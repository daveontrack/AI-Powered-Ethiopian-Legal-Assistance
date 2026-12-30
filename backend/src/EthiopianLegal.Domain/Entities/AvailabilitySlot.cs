using EthiopianLegal.Domain.Common;

namespace EthiopianLegal.Domain.Entities;

public sealed class AvailabilitySlot : Entity
{
    public Guid LawyerId { get; set; }
    public DateTimeOffset StartAt { get; set; }
    public DateTimeOffset EndAt { get; set; }
    public string TimeZone { get; set; } = "UTC";
    public bool IsBooked { get; set; }
}
