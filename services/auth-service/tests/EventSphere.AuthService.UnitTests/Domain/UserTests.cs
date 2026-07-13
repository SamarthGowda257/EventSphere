using EventSphere.AuthService.Domain.Entities;
using EventSphere.AuthService.Domain.Exceptions;
using FluentAssertions;
using Xunit;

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
        var user = User.Create("test@eventsphere.com", "hashed_password", "Customer", "John", "Doe");

        user.Should().NotBeNull();
        user.Id.Should().NotBeEmpty();
        user.Email.Should().Be("test@eventsphere.com");
        user.Role.Should().Be("Customer");
        user.FirstName.Should().Be("John");
        user.LastName.Should().Be("Doe");
        user.IsActive.Should().BeTrue();
        user.IsEmailVerified.Should().BeFalse();
        user.FailedLoginAttempts.Should().Be(0);
    }

    [Fact]
    public void Create_WithoutNames_ShouldDefaultToEmptyStrings()
    {
        var user = User.Create("test@eventsphere.com", "hash", "Customer");

        user.FirstName.Should().Be(string.Empty);
        user.LastName.Should().Be(string.Empty);
    }

    [Fact]
    public void Create_ShouldNormalizeEmail_ToLowercase()
    {
        var user = User.Create("User@EventSphere.COM", "hash", "Customer");

        user.Email.Should().Be("user@eventsphere.com");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null!)]
    public void Create_WithEmptyEmail_ShouldThrowDomainException(string? email)
    {
        var act = () => User.Create(email!, "hash", "Customer");
        act.Should().Throw<DomainException>().WithMessage("*Email*");
    }

    [Fact]
    public void Create_WithInvalidRole_ShouldThrowDomainException()
    {
        var act = () => User.Create("test@test.com", "hash", "SuperAdmin");
        act.Should().Throw<DomainException>().WithMessage("*Invalid role*");
    }

    [Fact]
    public void Create_ShouldRaiseDomainEvent_UserRegistered()
    {
        var user = User.Create("test@test.com", "hash", "Customer");

        user.DomainEvents.Should().ContainSingle()
            .Which.Should().BeOfType<EventSphere.AuthService.Domain.DomainEvents.UserRegisteredEvent>();
    }

    // ---------------------------------------------------------------------------
    // Lockout behavior
    // ---------------------------------------------------------------------------

    [Fact]
    public void RecordFailedLogin_After5Attempts_ShouldLockAccount()
    {
        var user = User.Create("test@test.com", "hash", "Customer");

        for (int i = 0; i < 5; i++) user.RecordFailedLogin();

        user.IsLockedOut().Should().BeTrue();
        user.LockoutExpiresAt.Should().NotBeNull()
            .And.BeCloseTo(DateTime.UtcNow.AddMinutes(15), precision: TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void RecordFailedLogin_LessThan5Attempts_ShouldNotLock()
    {
        var user = User.Create("test@test.com", "hash", "Customer");

        for (int i = 0; i < 4; i++) user.RecordFailedLogin();

        user.IsLockedOut().Should().BeFalse();
        user.FailedLoginAttempts.Should().Be(4);
    }

    [Fact]
    public void RecordSuccessfulLogin_ShouldResetFailedAttempts_AndLockout()
    {
        var user = User.Create("test@test.com", "hash", "Customer");
        user.RecordFailedLogin();
        user.RecordFailedLogin();

        user.RecordSuccessfulLogin();

        user.FailedLoginAttempts.Should().Be(0);
        user.IsLockedOut().Should().BeFalse();
        user.LastLoginAt.Should().NotBeNull();
    }

    // ---------------------------------------------------------------------------
    // Refresh token management
    // ---------------------------------------------------------------------------

    [Fact]
    public void AddRefreshToken_BeyondMaxSessions_ShouldRevokeOldestToken()
    {
        var user = User.Create("test@test.com", "hash", "Customer");

        for (int i = 0; i < 5; i++)
            user.AddRefreshToken(RefreshToken.Create(user.Id, $"hash{i}", null, null));

        // Act — 6th token pushes over limit
        user.AddRefreshToken(RefreshToken.Create(user.Id, "hash_new", null, null));

        var activeTokens = user.RefreshTokens.Where(t => t.IsActive()).ToList();
        activeTokens.Should().HaveCount(5);
        user.RefreshTokens.First().IsRevoked.Should().BeTrue();
    }

    // ---------------------------------------------------------------------------
    // Account deactivation
    // ---------------------------------------------------------------------------

    [Fact]
    public void Deactivate_ShouldRevokeAllRefreshTokens_AndMarkInactive()
    {
        var user = User.Create("test@test.com", "hash", "Customer");
        user.AddRefreshToken(RefreshToken.Create(user.Id, "hash1", null, null));
        user.AddRefreshToken(RefreshToken.Create(user.Id, "hash2", null, null));

        user.Deactivate("Policy violation");

        user.IsActive.Should().BeFalse();
        user.RefreshTokens.Should().AllSatisfy(t => t.IsRevoked.Should().BeTrue());
    }
}
