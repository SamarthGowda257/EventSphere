namespace EventSphere.AuthService.Domain.Entities;

/// <summary>
/// Refresh Token entity — owned by the User aggregate.
///
/// Security design decisions:
/// 1. We store a HASH of the token, never the raw value (same principle as passwords)
/// 2. Token is single-use — after rotation, old token is immediately revoked
/// 3. Tokens expire after 7 days; remembered devices can extend (future feature)
/// 4. Each token tracks the device/IP for security auditing
/// </summary>
public sealed class RefreshToken
{
    private RefreshToken() { }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }

    /// <summary>
    /// SHA-256 hash of the actual token value.
    /// NEVER store the raw token — treat it like a password.
    /// </summary>
    public string TokenHash { get; private set; } = string.Empty;

    public DateTime CreatedAt { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public bool IsRevoked { get; private set; }
    public string? RevokedReason { get; private set; }
    public DateTime? RevokedAt { get; private set; }

    /// <summary>Replaced by this token hash (rotation chain for audit)</summary>
    public string? ReplacedByTokenHash { get; private set; }

    /// <summary>IP address that requested this token — for security alerts</summary>
    public string? CreatedByIp { get; private set; }

    /// <summary>User-Agent string — for device detection</summary>
    public string? UserAgent { get; private set; }

    public static RefreshToken Create(
        Guid userId,
        string tokenHash,
        string? ipAddress,
        string? userAgent,
        int expiryDays = 7)
    {
        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = tokenHash,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(expiryDays),
            IsRevoked = false,
            CreatedByIp = ipAddress,
            UserAgent = userAgent
        };
    }

    public bool IsActive() => !IsRevoked && ExpiresAt > DateTime.UtcNow;

    public void Revoke(string reason, string? replacedByTokenHash = null)
    {
        IsRevoked = true;
        RevokedAt = DateTime.UtcNow;
        RevokedReason = reason;
        ReplacedByTokenHash = replacedByTokenHash;
    }
}
