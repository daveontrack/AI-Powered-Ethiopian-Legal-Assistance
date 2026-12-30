using EthiopianLegal.Domain.Common;

namespace EthiopianLegal.Domain.Entities;

public sealed class DraftVersion : Entity
{
    public Guid DraftDocumentId { get; set; }
    public int VersionNumber { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? ChangeNote { get; set; }
    public Guid? CreatedBy { get; set; }
    public DraftDocument DraftDocument { get; set; } = null!;
}
