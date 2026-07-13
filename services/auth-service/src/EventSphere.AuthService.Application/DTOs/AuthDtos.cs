namespace EventSphere.AuthService.Application.DTOs;

// ---------------------------------------------------------------------------
// Request DTOs — inbound data from API controllers
// Validation defined in Validators/ using FluentValidation
// ---------------------------------------------------------------------------

public record RegisterRequest(
    string Email,
    string Password,
    string Role = "Customer",
    string FirstName = "",
    string LastName = "");

public record LoginRequest(
    string Email,
    string Password);

public record RefreshTokenRequest(string? RefreshToken);

public record RevokeTokenRequest(string RefreshToken);

/// <summary>
/// Used by mobile clients sending refresh token in JSON body on logout.
/// Web clients use the httpOnly cookie automatically.
/// </summary>
public record LogoutRequest(string? RefreshToken);

// ---------------------------------------------------------------------------
// Response DTOs — outbound data to clients
// These are what get serialized to JSON — never expose domain entities
// ---------------------------------------------------------------------------

/// <summary>
/// Returned on successful login or token refresh.
/// AccessToken goes in memory on client; RefreshToken in httpOnly cookie.
/// </summary>
public record AuthResponse(
    string AccessToken,
    string TokenType,
    int ExpiresIn,
    string RefreshToken,
    DateTime RefreshTokenExpiresAt,
    UserClaimsDto User);

public record UserClaimsDto(
    Guid UserId,
    string Email,
    string Role,
    string FirstName,
    string LastName,
    bool IsEmailVerified);

/// <summary>
/// JWKS (JSON Web Key Set) — public keys for JWT verification.
/// Consumed by other services to validate JWT signatures without
/// sharing the private key. This is the RS256 advantage.
/// </summary>
public record JwksResponse(List<JsonWebKey> Keys);

public record JsonWebKey(
    string Kty,   // Key type: "RSA"
    string Use,   // Usage: "sig"
    string Kid,   // Key ID (for key rotation)
    string N,     // RSA modulus (base64url)
    string E,     // RSA exponent (base64url)
    string Alg);  // Algorithm: "RS256"
