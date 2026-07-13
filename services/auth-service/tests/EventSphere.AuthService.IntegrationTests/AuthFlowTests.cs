using EventSphere.AuthService.API.Controllers;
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
            // Remove the existing DbContext configuration (which uses SQL Server)
            services.RemoveAll(typeof(DbContextOptions<AuthDbContext>));

            // Add an in-memory database for testing
            services.AddDbContext<AuthDbContext>(options =>
            {
                options.UseInMemoryDatabase("AuthServiceIntegrationTestDb");
            });
        });

        // Set the environment to Development to bypass KeyVault in tests
        builder.UseEnvironment("Development");
    }
}

public class AuthFlowTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public AuthFlowTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Registration_Login_Refresh_Flow_ShouldSucceed()
    {
        // =====================================================================
        // 1. REGISTER
        // =====================================================================
        var email = $"test{Guid.NewGuid()}@eventsphere.com";
        var password = "SecurePassword123!";
        var registerRequest = new RegisterRequest(email, password, "Customer");

        var registerResponse = await _client.PostAsJsonAsync("/api/v1/auth/register", registerRequest);

        registerResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var registerResult = await registerResponse.Content.ReadFromJsonAsync<AuthResponse>();
        
        registerResult.Should().NotBeNull();
        registerResult!.AccessToken.Should().NotBeNullOrEmpty();
        registerResult.User.Email.Should().Be(email);

        // Verify httpOnly cookie was set for Refresh Token
        var setCookieHeader = registerResponse.Headers.GetValues("Set-Cookie").FirstOrDefault();
        setCookieHeader.Should().Contain("refreshToken=");
        setCookieHeader.Should().Contain("HttpOnly");

        // Extract the raw cookie to send in subsequent requests
        var refreshTokenCookie = setCookieHeader!.Split(';').First(c => c.StartsWith("refreshToken="));

        // =====================================================================
        // 2. LOGIN
        // =====================================================================
        var loginRequest = new LoginRequest(email, password);
        var loginResponse = await _client.PostAsJsonAsync("/api/v1/auth/login", loginRequest);

        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<AuthResponse>();
        
        loginResult.Should().NotBeNull();
        loginResult!.AccessToken.Should().NotBeNullOrEmpty();
        
        // Grab the new refresh token cookie
        var newSetCookieHeader = loginResponse.Headers.GetValues("Set-Cookie").FirstOrDefault();
        var newRefreshTokenCookie = newSetCookieHeader!.Split(';').First(c => c.StartsWith("refreshToken="));

        // =====================================================================
        // 3. REFRESH TOKEN
        // =====================================================================
        var refreshRequest = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/refresh");
        refreshRequest.Headers.Add("Cookie", newRefreshTokenCookie); // Send the cookie

        var refreshResponse = await _client.SendAsync(refreshRequest);

        refreshResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var refreshResult = await refreshResponse.Content.ReadFromJsonAsync<AuthResponse>();

        refreshResult.Should().NotBeNull();
        refreshResult!.AccessToken.Should().NotBeNullOrEmpty();
        
        // Refreshing should grant a NEW refresh token cookie
        var refreshSetCookieHeader = refreshResponse.Headers.GetValues("Set-Cookie").FirstOrDefault();
        refreshSetCookieHeader.Should().Contain("refreshToken=");
        
        // Ensure the token value actually changed (Token Rotation)
        var rotatedRefreshTokenCookie = refreshSetCookieHeader!.Split(';').First(c => c.StartsWith("refreshToken="));
        rotatedRefreshTokenCookie.Should().NotBe(newRefreshTokenCookie);
    }
}
