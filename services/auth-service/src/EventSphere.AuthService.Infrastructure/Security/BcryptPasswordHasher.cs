using EventSphere.AuthService.Application.Interfaces;
using BCrypt.Net;

namespace EventSphere.AuthService.Infrastructure.Security;

/// <summary>
/// BCrypt password hasher — implements the IPasswordHasher port.
///
/// Why BCrypt over SHA-256 or MD5?
/// - BCrypt is intentionally slow (work factor 12 = ~300ms) — frustrates brute force
/// - BCrypt includes a built-in salt — prevents rainbow table attacks
/// - Work factor is configurable — increase as hardware gets faster (future-proof)
/// - MD5 and SHA-256 are cryptographic hashes, NOT password hashes (don't use them)
/// - Argon2id is theoretically better but BCrypt is battle-tested and widely supported
///
/// Work factor 12: ~300ms on modern hardware. Acceptable for login.
/// Never go below 10. Consider 13+ for admin accounts.
/// </summary>
public sealed class BcryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;

    public string Hash(string password)
    {
        // BCrypt.EnhancedHashPassword handles passwords > 72 bytes via SHA-384 pre-hash
        // Standard BCrypt has a 72-byte limit — EnhancedHash removes this limitation
        return BCrypt.Net.BCrypt.EnhancedHashPassword(password, WorkFactor);
    }

    public bool Verify(string password, string hash)
    {
        // timing-safe comparison is handled internally by BCrypt
        return BCrypt.Net.BCrypt.EnhancedVerify(password, hash);
    }
}
