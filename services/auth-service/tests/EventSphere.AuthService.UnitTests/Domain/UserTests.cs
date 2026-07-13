using EventSphere.AuthService.Domain.Entities;
using EventSphere.AuthService.Domain.Exceptions;
using FluentAssertions;

namespace EventSphere.AuthService.UnitTests.Domain;

/// <summary>
/// Unit tests for the User aggregate root.
///
/// Testing philosophy for domain entities:
/// - No mocks needed — pure domain logic is deterministic
/// - Test BEHAVIOR, not implementation details
/// - Each test should document a business rule
/// - Test names follow: Given_When_Then pattern
///
/// These tests prove that our domain logic is correct in isolation.
/// They run in milliseconds — no DB, no HTTP, no external dependencies.
/// </summary>
public sealed class UserTests
{
    // ---------------------------------------------------------------------------
    // User.Create
    // ---------------------------------------------------------------------------

    [Fact]
    public void Create_WithValidData_ShouldCreateUser()
    {
        // Arrange
        var email = "test@eventsphere.com";
        var passwordHash = "hashed_password_value";
        var role = "Customer";

        // Act
        var user = User.Create(email, passwordHash, role);

        // Assert
        user.Should().NotBeNull();
        user.Id.Should().NotBeEmpty();
        user.Email.Should().Be(email);
        user.Role.Should().Be(role);
        user.IsActive.Should().BeTrue();
        user.IsEmailVerified.Should().BeFalse();
        user.FailedLoginAttempts.Should().Be(0);
    }

    [Fact]
    public void Create_ShouldNormalizeEmail_ToLowercase()
    {
        // Arrange & Act
        var user = User.Create("User@EventSphere.COM", "hash", "Customer");

        // Assert
        user.Email.Should().Be("user@eventsphere.com");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null!)]
    public void Create_WithEmptyEmail_ShouldThrowDomainException(string? email)
    {
        // Act & Assert
        var act = () => User.Create(email!, "hash", "Customer");
        act.Should().Throw<DomainException>()
           .WithMessage("*Email*");
    }

    [Fact]
    public void Create_WithInvalidRole_ShouldThrowDomainException()
    {
        // Arrange & Act & Assert
        var act = () => User.Create("test@test.com", "hash", "SuperAdmin");
        act.Should().Throw<DomainException>()
           .WithMessage("*Invalid role*");
    }

    [Fact]
    public void Create_ShouldRaiseDomainEvent_UserRegistered()
    {
        // Arrange & Act
        var user = User.Create("test@test.com", "hash", "Customer");

        // Assert — domain events are raised synchronously before persistence
        user.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<Domain.DomainEvents.UserRegisteredEvent>();
    }

    // ---------------------------------------------------------------------------
    // Lockout behavior
    // ---------------------------------------------------------------------------

    [Fact]
    public void RecordFailedLogin_After5Attempts_ShouldLockAccount()
    {
        // Arrange
        var user = User.Create("test@test.com", "hash", "Customer");

        // Act
        for (int i = 0; i < 5; i++)
        {
            user.RecordFailedLogin();
        }

        // Assert — this is the business rule being tested
        user.IsLockedOut().Should().BeTrue();
        user.LockoutExpiresAt.Should().NotBeNull()
            .And.BeCloseTo(DateTime.UtcNow.AddMinutes(15), precision: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void RecordSuccessfulLogin_ShouldResetFailedAttempts()
    {
        // Arrange
        var user = User.Create("test@test.com", "hash", "Customer");
        user.RecordFailedLogin();
        user.RecordFailedLogin();

        // Act
        user.RecordSuccessfulLogin();

        // Assert
        user.FailedLoginAttempts.Should().Be(0);
        user.IsLockedOut().Should().BeFalse();
    }

    // ---------------------------------------------------------------------------
    // Refresh token management
    // ---------------------------------------------------------------------------

    [Fact]
    public void AddRefreshToken_BeyondMaxSessions_ShouldRevokeOldestToken()
    {
        // Arrange
        var user = User.Create("test@test.com", "hash", "Customer");

        // Add 5 tokens (the maximum)
        for (int i = 0; i < 5; i++)
        {
            user.AddRefreshToken(RefreshToken.Create(user.Id, $"hash{i}", null, null));
        }

        var tokensBeforeNewSession = user.RefreshTokens
            .Where(t => !t.IsRevoked).Count();

        // Act — add a 6th token, pushing it over the limit
        user.AddRefreshToken(RefreshToken.Create(user.Id, "hash_new", null, null));

        // Assert — oldest session revoked, only 5 active remain
        var activeTokens = user.RefreshTokens.Where(t => t.IsActive()).ToList();
        activeTokens.Should().HaveCount(5);

        // The oldest token should be revoked
        user.RefreshTokens.First().IsRevoked.Should().BeTrue();
    }

    // ---------------------------------------------------------------------------
    // Account deactivation
    // ---------------------------------------------------------------------------

    [Fact]
    public void Deactivate_ShouldRevokeAllRefreshTokens()
    {
        // Arrange
        var user = User.Create("test@test.com", "hash", "Customer");
        user.AddRefreshToken(RefreshToken.Create(user.Id, "hash1", null, null));
        user.AddRefreshToken(RefreshToken.Create(user.Id, "hash2", null, null));

        // Act
        user.Deactivate("Policy violation");

        // Assert
        user.IsActive.Should().BeFalse();
        user.RefreshTokens.Should().AllSatisfy(t => t.IsRevoked.Should().BeTrue());
    }
}
