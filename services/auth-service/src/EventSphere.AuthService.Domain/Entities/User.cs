namespace EventSphere.AuthService.Domain.Entities;

/// <summary>
/// User aggregate root in the Auth bounded context.
///
/// Design note — why is this different from UserService's User entity?
/// In DDD, different bounded contexts can have different representations of
/// the same "real-world" concept. Auth context only cares about credentials
/// and security claims — not profile data (that belongs to User Service).
///
/// This entity owns: identity, credentials, refresh tokens, roles.
/// It does NOT own: display name, avatar, preferences.
/// </summary>
public sealed class User
{
    // Private constructor enforces creation through factory method.
    // This prevents creating a User in an invalid state.
    private User() { }

    public Guid Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string Role { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public bool IsEmailVerified { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastLoginAt { get; private set; }
    public int FailedLoginAttempts { get; private set; }
    public DateTime? LockoutExpiresAt { get; private set; }

    // Navigation property — owned by this aggregate
    private readonly List<RefreshToken> _refreshTokens = new();
    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    // Domain Events raised by this aggregate (internal, before persistence)
    private readonly List<DomainEvents.IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<DomainEvents.IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Factory method — the only way to create a valid User.
    /// All invariants (non-empty email, valid role) enforced here.
    /// </summary>
    public static User Create(string email, string passwordHash, string role, string firstName = "", string lastName = "")
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new Exceptions.DomainException("Email cannot be empty.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new Exceptions.DomainException("Password hash cannot be empty.");

        if (!UserRole.IsValid(role))
            throw new Exceptions.DomainException($"Invalid role: {role}");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email.ToLowerInvariant().Trim(),
            PasswordHash = passwordHash,
            Role = role,
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            IsActive = true,
            IsEmailVerified = false,
            CreatedAt = DateTime.UtcNow,
            FailedLoginAttempts = 0
        };

        user._domainEvents.Add(new DomainEvents.UserRegisteredEvent(user.Id, user.Email, user.Role));

        return user;
    }

    /// <summary>
    /// Records a successful login. Resets lockout state.
    /// </summary>
    public void RecordSuccessfulLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        FailedLoginAttempts = 0;
        LockoutExpiresAt = null;
    }

    /// <summary>
    /// Records a failed login attempt. Locks account after 5 failures.
    /// This is a domain rule — the number 5 and lockout duration belong here.
    /// </summary>
    public void RecordFailedLogin()
    {
        FailedLoginAttempts++;

        const int maxAttempts = 5;
        const int lockoutMinutes = 15;

        if (FailedLoginAttempts >= maxAttempts)
        {
            LockoutExpiresAt = DateTime.UtcNow.AddMinutes(lockoutMinutes);
        }
    }

    /// <summary>
    /// Checks if account is currently locked out.
    /// </summary>
    public bool IsLockedOut()
    {
        return LockoutExpiresAt.HasValue && LockoutExpiresAt.Value > DateTime.UtcNow;
    }

    /// <summary>
    /// Adds a new refresh token. Automatically revokes older tokens beyond limit.
    /// Production allows a user to be logged in on max 5 devices.
    /// </summary>
    public void AddRefreshToken(RefreshToken token)
    {
        const int maxActiveSessions = 5;

        _refreshTokens.Add(token);

        // Revoke oldest active tokens if over session limit
        var activeTokens = _refreshTokens
            .Where(t => !t.IsRevoked && t.ExpiresAt > DateTime.UtcNow)
            .OrderBy(t => t.CreatedAt)
            .ToList();

        if (activeTokens.Count > maxActiveSessions)
        {
            var tokensToRevoke = activeTokens.Take(activeTokens.Count - maxActiveSessions);
            foreach (var oldToken in tokensToRevoke)
            {
                oldToken.Revoke("Exceeded max active sessions");
            }
        }
    }

    /// <summary>
    /// Deactivates the user account. Revokes all active refresh tokens.
    /// Used by Admin Service when suspending an account.
    /// </summary>
    public void Deactivate(string reason)
    {
        IsActive = false;

        foreach (var token in _refreshTokens.Where(t => !t.IsRevoked))
        {
            token.Revoke(reason);
        }

        _domainEvents.Add(new DomainEvents.UserDeactivatedEvent(Id, reason));
    }

    public void VerifyEmail()
    {
        IsEmailVerified = true;
    }

    public void ClearDomainEvents() => _domainEvents.Clear();
}
