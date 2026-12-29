using System.Text.Json;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Infrastructure.Persistence;

namespace EthiopianLegal.Infrastructure.Auditing;

/// <summary>
/// Appends audit rows to <c>platform.audit_entries</c> through the existing context.
/// </summary>
public sealed class AuditWriter(LegalAssistanceDbContext context) : IAuditWriter
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task RecordAsync(
        string action,
        string? resourceType,
        string? resourceId,
        Guid? actorId,
        object? details = null,
        CancellationToken cancellationToken = default)
    {
        var entry = new AuditEntry
        {
            Action = action,
            ResourceType = resourceType,
            ResourceId = resourceId,
            ActorId = actorId,
            Details = details is null ? null : JsonSerializer.Serialize(details, SerializerOptions),
        };

        await context.AuditEntries.AddAsync(entry, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}
