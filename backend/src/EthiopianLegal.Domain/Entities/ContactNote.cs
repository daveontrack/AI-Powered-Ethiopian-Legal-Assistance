using EthiopianLegal.Domain.Common;

namespace EthiopianLegal.Domain.Entities;

public sealed class ContactNote : Entity
{
    public Guid ContactId { get; set; }
    public string Text { get; set; } = string.Empty;
    public Guid? CreatedBy { get; set; }
    public Contact Contact { get; set; } = null!;
}
