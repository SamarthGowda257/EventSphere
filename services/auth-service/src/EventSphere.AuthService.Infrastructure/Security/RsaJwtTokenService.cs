using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EventSphere.AuthService.Application.Interfaces;
using EventSphere.AuthService.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace EventSphere.AuthService.Infrastructure.Security;

/// <summary>
/// Configuration for JWT settings.
/// In production, PrivateKeyPem and PublicKeyPem come from Azure Key Vault.
/// In development, PrivateKeyPath and PublicKeyPath are used as a fallback.
/// </summary>
public sealed class JwtSettings
{
    public const string SectionName = "Jwt";
    public string Issuer                 { get; init; } = string.Empty;
    public string Audience               { get; init; } = string.Empty;
    public int    AccessTokenExpiryMinutes { get; init; } = 15;

    // Production: these come from Azure Key Vault (as plaintext PEM string secrets)
    public string? PrivateKeyPem  { get; init; }
    public string? PublicKeyPem   { get; init; }

    // Development only: fall back to .pem files in the keys/ directory
    public string PrivateKeyPath { get; init; } = "keys/private.pem";
    public string PublicKeyPath  { get; init; } = "keys/public.pem";

    public string KeyId { get; init; } = "eventsphere-key-v1";
}

/// <summary>
/// RS256 JWT token service.
///
/// Why RS256 (asymmetric) over HS256 (symmetric)?
///
/// HS256: Both signing AND verification use the same secret.
///   → Every service that verifies tokens MUST have the secret.
///   → Secret rotation requires updating ALL services simultaneously.
///   → Compromised secret in one service → all tokens can be forged.
///
/// RS256: Auth Service holds the PRIVATE key (signs tokens).
///        All other services have the PUBLIC key (verify only).
///   → Other services cannot forge tokens — they can only verify.
///   → Private key never leaves Auth Service.
///   → JWKS endpoint (/well-known/jwks.json) exposes the public key.
///   → This is exactly how Auth0, Azure AD, and Google OAuth work.
///
/// Key loading priority:
///   1. Jwt:PrivateKeyPem / Jwt:PublicKeyPem  (Azure Key Vault secret — production)
///   2. Jwt:PrivateKeyPath / Jwt:PublicKeyPath (PEM file — local development only)
/// </summary>
public sealed class RsaJwtTokenService : ITokenService
{
    private readonly JwtSettings _settings;
    private readonly RSA _privateKey;
    private readonly RSA _publicKey;

    public RsaJwtTokenService(IOptions<JwtSettings> settings)
    {
        _settings = settings.Value;

        _privateKey = RSA.Create();
        _publicKey  = RSA.Create();

        LoadPrivateKey();
        LoadPublicKey();
    }

    private void LoadPrivateKey()
    {
        if (!string.IsNullOrWhiteSpace(_settings.PrivateKeyPem))
        {
            // Key Vault secret path — PEM content provided as a configuration string
            _privateKey.ImportFromPem(_settings.PrivateKeyPem);
        }
        else if (File.Exists(_settings.PrivateKeyPath))
        {
            // Local development fallback — reads .pem file from the keys/ directory
            _privateKey.ImportFromPem(File.ReadAllText(_settings.PrivateKeyPath));
        }
        else
        {
            throw new InvalidOperationException(
                "RSA private key not configured. Set 'Jwt:PrivateKeyPem' (Key Vault) " +
                $"or ensure the file exists at '{_settings.PrivateKeyPath}' (dev).");
        }
    }

    private void LoadPublicKey()
    {
        if (!string.IsNullOrWhiteSpace(_settings.PublicKeyPem))
        {
            _publicKey.ImportFromPem(_settings.PublicKeyPem);
        }
        else if (File.Exists(_settings.PublicKeyPath))
        {
            _publicKey.ImportFromPem(File.ReadAllText(_settings.PublicKeyPath));
        }
        else
        {
            throw new InvalidOperationException(
                "RSA public key not configured. Set 'Jwt:PublicKeyPem' (Key Vault) " +
                $"or ensure the file exists at '{_settings.PublicKeyPath}' (dev).");
        }
    }

    public (string Token, DateTime ExpiresAt) GenerateAccessToken(User user)
    {
        var signingCredentials = new SigningCredentials(
            new RsaSecurityKey(_privateKey) { KeyId = _settings.KeyId },
            SecurityAlgorithms.RsaSha256);

        var expiresAt = DateTime.UtcNow.AddMinutes(_settings.AccessTokenExpiryMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub,   user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat,
                DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64),
            new(ClaimTypes.Role,     user.Role),
            new("email_verified",    user.IsEmailVerified.ToString().ToLower()),
            new("uid",               user.Id.ToString())
        };

        var token = new JwtSecurityToken(
            issuer:             _settings.Issuer,
            audience:           _settings.Audience,
            claims:             claims,
            notBefore:          DateTime.UtcNow,
            expires:            expiresAt,
            signingCredentials: signingCredentials);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
        return (tokenString, expiresAt);
    }

    public string GenerateRefreshTokenValue()
    {
        // 64 bytes = 512 bits of entropy — cryptographically secure random
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }

    public string HashToken(string tokenValue)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(tokenValue));
        return Convert.ToBase64String(bytes);
    }

    public string GetPublicKeyJwks()
    {
        var parameters = _publicKey.ExportParameters(includePrivateParameters: false);
        var n = Base64UrlEncoder.Encode(parameters.Modulus!);
        var e = Base64UrlEncoder.Encode(parameters.Exponent!);

        return System.Text.Json.JsonSerializer.Serialize(new
        {
            keys = new[]
            {
                new
                {
                    kty = "RSA",
                    use = "sig",
                    kid = _settings.KeyId,
                    n   = n,
                    e   = e,
                    alg = "RS256"
                }
            }
        });
    }
}
