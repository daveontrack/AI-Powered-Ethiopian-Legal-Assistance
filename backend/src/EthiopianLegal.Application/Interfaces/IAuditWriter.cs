namespace EthiopianLegal.Application.Interfaces;

/// <summary>
/// Appends entries to the platform audit trail. Implemented in Infrastructure.
/// </summary>
public interface IAuditWriter
{
    /// <summary>Records one audit entry.</summary>
    /// <param name="action">Action name, for example <c>identity.profile-created</c>.</param>
    /// <param name="resourceType">Affected resource type, for example <c>user_profile</c>.</param>
    /// <param name="resourceId">Affected resource identifier.</param>
    /// <param name="actorId">Actor identifier, or <c>null</c> for an anonymous actor.</param>
    /// <param name="details">Optional object serialized as JSON.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    Task RecordAsync(
        string action,
        string? resourceType,
        string? resourceId,
        Guid? actorId,
        object? details = null,
        CancellationToken cancellationToken = default);
}
