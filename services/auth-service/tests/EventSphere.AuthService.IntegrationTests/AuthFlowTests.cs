using EventSphere.AuthService.Application.DTOs;
using EventSphere.AuthService.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace EventSphere.AuthService.IntegrationTests;

/// <summary>
/// Custom WebApplicationFactory for Integration Tests.
/// Replaces the real SQL Server DbContext with an In-Memory database.
/// Ensures tests run fast and isolated without needing a real DB container.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            services.RemoveAll(typeof(DbContextOptions<AuthDbContext>));
            services.AddDbContext<AuthDbContext>(options =>
            {
                // Use a unique DB name per test run to prevent test contamination
                options.UseInMemoryDatabase($"AuthServiceTests_{Guid.NewGuid()}");
            });
        });

        builder.UseEnvironment("Development");
    }
}

public class AuthFlowTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthFlowTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
        // Tell the backend we are a mobile client so refresh tokens
        // come back in the JSON body (not httpOnly cookie)
        _client.DefaultRequestHeaders.Add("X-Client-Type", "mobile");
    }

    // =========================================================================
    // Helper
    // =========================================================================
    private static RegisterRequest MakeRegisterRequest(string? email = null) =>
        new(
            Email:     email ?? $"test-{Guid.NewGuid():N}@eventsphere.com",
            Password:  "SecurePassword123!",
            Role:      "Customer",
            FirstName: "John",
            LastName:  "Doe");

    // =========================================================================
    // Full happy path: Register → Login → Refresh → Logout → GET /me
    // =========================================================================
    [Fact]
    public async Task FullAuthFlow_ShouldSucceed()
    {
        var req = MakeRegisterRequest();

        // 1. REGISTER
        var regResp = await _client.PostAsJsonAsync("/api/v1/auth/register", req);
        regResp.StatusCode.Should().Be(HttpStatusCode.Created);

        var regResult = await regResp.Content.ReadFromJsonAsync<AuthResponse>();
        regResult.Should().NotBeNull();
        regResult!.AccessToken.Should().NotBeNullOrEmpty();
        regResult.RefreshToken.Should().NotBeNullOrEmpty("mobile client expects token in body");
        regResult.User.Email.Should().Be(req.Email.ToLowerInvariant());
        regResult.User.FirstName.Should().Be("John");
        regResult.User.LastName.Should().Be("Doe");

        // 2. LOGIN
        var loginResp = await _client.PostAsJsonAsync("/api/v1/auth/login",
            new LoginRequest(req.Email, req.Password));
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var loginResult = await loginResp.Content.ReadFromJsonAsync<AuthResponse>();
        loginResult.Should().NotBeNull();
        var refreshToken = loginResult!.RefreshToken;
        refreshToken.Should().NotBeNullOrEmpty();

        // 3. REFRESH (token rotation)
        var refreshResp = await _client.PostAsJsonAsync("/api/v1/auth/refresh",
            new RefreshTokenRequest(refreshToken));
        refreshResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var refreshResult = await refreshResp.Content.ReadFromJsonAsync<AuthResponse>();
        refreshResult.Should().NotBeNull();
        refreshResult!.AccessToken.Should().NotBeNullOrEmpty();
        refreshResult.RefreshToken.Should().NotBeNullOrEmpty();
        // Token rotation — new refresh token must differ from the one used
        refreshResult.RefreshToken.Should().NotBe(refreshToken);

        var newAccessToken = refreshResult.AccessToken;

        // 4. GET /me (authenticated)
        var meRequest = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/me");
        meRequest.Headers.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", newAccessToken);
        var meResp = await _client.SendAsync(meRequest);
        meResp.StatusCode.Should().Be(HttpStatusCode.OK);

        var me = await meResp.Content.ReadFromJsonAsync<UserClaimsDto>();
        me.Should().NotBeNull();
        me!.Email.Should().Be(req.Email.ToLowerInvariant());
        me.Role.Should().Be("Customer");

        // 5. LOGOUT
        var logoutResp = await _client.PostAsJsonAsync("/api/v1/auth/logout",
            new LogoutRequest(refreshResult.RefreshToken));
        logoutResp.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // 6. Verify refresh token is now invalid
        var afterLogoutResp = await _client.PostAsJsonAsync("/api/v1/auth/refresh",
            new RefreshTokenRequest(refreshResult.RefreshToken));
        afterLogoutResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // =========================================================================
    // Negative cases
    // =========================================================================

    [Fact]
    public async Task Register_WithDuplicateEmail_ShouldReturn422()
    {
        var req = MakeRegisterRequest();
        await _client.PostAsJsonAsync("/api/v1/auth/register", req);

        var dupResp = await _client.PostAsJsonAsync("/api/v1/auth/register", req);
        dupResp.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ShouldReturn401()
    {
        var req = MakeRegisterRequest();
        await _client.PostAsJsonAsync("/api/v1/auth/register", req);

        var resp = await _client.PostAsJsonAsync("/api/v1/auth/login",
            new LoginRequest(req.Email, "WrongPassword!"));
        resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_WithNonExistentEmail_ShouldReturn401()
    {
        var resp = await _client.PostAsJsonAsync("/api/v1/auth/login",
            new LoginRequest("ghost@eventsphere.com", "Password123!"));
        resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_After5FailedAttempts_ShouldReturn401WithLockoutMessage()
    {
        var req = MakeRegisterRequest();
        await _client.PostAsJsonAsync("/api/v1/auth/register", req);

        // Trigger lockout
        for (int i = 0; i < 5; i++)
        {
            await _client.PostAsJsonAsync("/api/v1/auth/login",
                new LoginRequest(req.Email, "WrongPassword!"));
        }

        // Now try with correct password — should still be locked
        var lockedResp = await _client.PostAsJsonAsync("/api/v1/auth/login",
            new LoginRequest(req.Email, req.Password));

        lockedResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        var body = await lockedResp.Content.ReadAsStringAsync();
        body.Should().Contain("locked", because: "the account lockout message should be included");
    }

    [Fact]
    public async Task RefreshToken_WithInvalidToken_ShouldReturn401()
    {
        var resp = await _client.PostAsJsonAsync("/api/v1/auth/refresh",
            new RefreshTokenRequest("this.is.not.a.real.token"));
        resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetMe_WithoutToken_ShouldReturn401()
    {
        // No Authorization header
        var resp = await _client.GetAsync("/api/v1/auth/me");
        resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Logout_WithNoToken_ShouldReturn204_Idempotent()
    {
        // Logout with no token — should be gracefully idempotent
        var resp = await _client.PostAsJsonAsync("/api/v1/auth/logout",
            new LogoutRequest(null));
        resp.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Register_WithInvalidEmail_ShouldReturn400()
    {
        var req = new RegisterRequest("not-an-email", "Password123!", "Customer");
        var resp = await _client.PostAsJsonAsync("/api/v1/auth/register", req);
        resp.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task Register_WithWeakPassword_ShouldReturn400()
    {
        var req = new RegisterRequest("valid@eventsphere.com", "weak", "Customer");
        var resp = await _client.PostAsJsonAsync("/api/v1/auth/register", req);
        resp.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.UnprocessableEntity);
    }
}
