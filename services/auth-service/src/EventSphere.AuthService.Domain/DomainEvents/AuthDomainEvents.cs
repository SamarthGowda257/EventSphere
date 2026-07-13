namespace EventSphere.AuthService.Domain.DomainEvents;

/// <summary>
/// Marker interface for domain events.
///
/// Domain events represent something that happened in the domain.
/// They are facts — past tense, immutable.
/// They are published AFTER the transaction succeeds.
///
/// Do NOT confuse with Integration Events (Service Bus messages).
/// Domain Events → within this process, before Service Bus publish
/// Integration Events → cross-service, on Azure Service Bus
/// </summary>
public interface IDomainEvent
{
    Guid EventId { get; }
    DateTime OccurredAt { get; }
}

/// <summary>
/// Raised when a new user registers.
/// This triggers: welcome email, profile creation in User Service.
/// </summary>
public sealed record UserRegisteredEvent(
    Guid UserId,
    string Email,
    string Role) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

/// <summary>
/// Raised when a user account is deactivated by admin.
/// This triggers: revoking all active sessions, notifying user.
/// </summary>
public sealed record UserDeactivatedEvent(
    Guid UserId,
    string Reason) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

/// <summary>
/// Raised when an account is locked due to too many failed attempts.
/// This triggers: security alert email.
/// </summary>
public sealed record AccountLockedEvent(
    Guid UserId,
    string Email,
    string IpAddress,
    DateTime LockedUntil) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}
