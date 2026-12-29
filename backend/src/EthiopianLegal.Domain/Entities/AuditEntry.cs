using EthiopianLegal.Domain.Common;

namespace EthiopianLegal.Domain.Entities;

/// <summary>
/// Append-only record of a security- or data-relevant action.
/// The Administration module reads it through its audit report endpoints.
/// </summary>
public sealed class AuditEntry : Entity
{
    /// <summary>Gets or sets the action name, for example <c>auth.sign-in</c>.</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Gets or sets the affected resource type, for example <c>case</c>.</summary>
    public string? ResourceType { get; set; }

    /// <summary>Gets or sets the affected resource identifier.</summary>
    public string? ResourceId { get; set; }

    /// <summary>Gets or sets the actor identifier. <c>null</c> for anonymous actors.</summary>
    public Guid? ActorId { get; set; }

    /// <summary>Gets or sets the request correlation identifier.</summary>
    public string? CorrelationId { get; set; }

    /// <summary>Gets or sets the remote IP address of the actor.</summary>
    public string? IpAddress { get; set; }

    /// <summary>Gets or sets extra structured data serialized as JSON.</summary>
    public string? Details { get; set; }
}
