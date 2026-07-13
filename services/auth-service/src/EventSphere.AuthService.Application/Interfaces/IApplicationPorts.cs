using EventSphere.AuthService.Domain.Entities;
using EventSphere.AuthService.Domain.DomainEvents;

namespace EventSphere.AuthService.Application.Interfaces;

/// <summary>
/// Port (interface) for password hashing.
/// Implemented in Infrastructure using BCrypt.
///
/// Why an interface?
/// - Unit tests can use a no-op implementation (no BCrypt overhead)
/// - Future: swap BCrypt for Argon2 without touching Application layer
/// - Makes the hashing algorithm a configuration concern, not a code change
/// </summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

/// <summary>
/// Port for JWT generation and refresh token operations.
/// Implemented in Infrastructure using System.IdentityModel.Tokens.Jwt.
/// </summary>
public interface ITokenService
{
    /// <summary>Generates a signed JWT access token. Returns (token, expiry).</summary>
    (string Token, DateTime ExpiresAt) GenerateAccessToken(User user);

    /// <summary>Generates a cryptographically random refresh token value.</summary>
    string GenerateRefreshTokenValue();

    /// <summary>SHA-256 hashes a token value for safe DB storage.</summary>
    string HashToken(string tokenValue);

    /// <summary>
    /// Returns the current RS256 public key as a JWKS-compatible JSON string.
    /// Used by the /.well-known/jwks.json endpoint consumed by other services.
    /// </summary>
    string GetPublicKeyJwks();
}

/// <summary>
/// Port for dispatching domain events to integration event publishers.
/// This is the bridge between Domain Events (internal) and Integration Events (Service Bus).
/// </summary>
public interface IDomainEventDispatcher
{
    Task DispatchAsync(
        IReadOnlyCollection<IDomainEvent> domainEvents,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Port for publishing integration events to Azure Service Bus.
/// Domain events that cross service boundaries become integration events.
/// </summary>
public interface IEventBusPublisher
{
    Task PublishAsync<T>(T integrationEvent, CancellationToken cancellationToken = default)
        where T : class;
}
