using EventSphere.AuthService.Application.Commands.Login;
using EventSphere.AuthService.Application.Commands.RefreshToken;
using EventSphere.AuthService.Application.Commands.Register;
using EventSphere.AuthService.Application.Commands.Logout;
using EventSphere.AuthService.Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace EventSphere.AuthService.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public sealed class AuthController : ControllerBase
{
    private readonly ISender _mediator;
    private readonly ILogger<AuthController> _logger;

    // Mobile clients send this header so the API knows to return the
    // refresh token in the JSON body (instead of httpOnly cookie only).
    // Expo native cannot reliably persist httpOnly cookies across requests.
    private const string MobileClientHeader = "X-Client-Type";
    private const string MobileClientValue  = "mobile";

    public AuthController(ISender mediator, ILogger<AuthController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Register a new user account.
    /// Returns access token immediately (register + auto-login pattern).
    /// Refresh token is set as httpOnly cookie (web) or returned in body (mobile).
    /// </summary>
    [HttpPost("register")]
    [EnableRateLimiting("AuthPolicy")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var command = new RegisterCommand(
            Email:     request.Email,
            Password:  request.Password,
            Role:      request.Role,
            FirstName: request.FirstName,
            LastName:  request.LastName);

        var result = await _mediator.Send(command, cancellationToken);

        var isMobile = IsMobileClient();

        // Web: set httpOnly cookie; Mobile: token returned in JSON body
        if (!isMobile) SetRefreshTokenCookie(result.RefreshToken, result.RefreshTokenExpiresAt);

        var response = new AuthResponse(
            AccessToken:          result.AccessToken,
            TokenType:            result.TokenType,
            ExpiresIn:            result.ExpiresIn,
            RefreshToken:         isMobile ? result.RefreshToken : string.Empty,
            RefreshTokenExpiresAt: result.RefreshTokenExpiresAt,
            User:                 result.User);

        return CreatedAtAction(nameof(Register), response);
    }

    /// <summary>
    /// Authenticate with email + password.
    /// Returns access token + (httpOnly cookie or JSON body) refresh token.
    /// </summary>
    [HttpPost("login")]
    [EnableRateLimiting("AuthPolicy")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers.UserAgent.ToString();

        var command = new LoginCommand(
            Email:     request.Email,
            Password:  request.Password,
            IpAddress: ipAddress,
            UserAgent: userAgent);

        var result = await _mediator.Send(command, cancellationToken);

        var isMobile = IsMobileClient();
        if (!isMobile) SetRefreshTokenCookie(result.RefreshToken, result.RefreshTokenExpiresAt);

        return Ok(new AuthResponse(
            AccessToken:          result.AccessToken,
            TokenType:            result.TokenType,
            ExpiresIn:            result.ExpiresIn,
            RefreshToken:         isMobile ? result.RefreshToken : string.Empty,
            RefreshTokenExpiresAt: result.RefreshTokenExpiresAt,
            User:                 result.User));
    }

    /// <summary>
    /// Exchange a refresh token for a new access token + rotated refresh token.
    /// Web: reads from httpOnly cookie. Mobile: reads from Authorization-style header or body.
    /// </summary>
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshToken(
        [FromBody] RefreshTokenRequest? body,
        CancellationToken cancellationToken)
    {
        // Mobile sends token in request body; web reads it from cookie
        var isMobile = IsMobileClient();
        var refreshToken = isMobile
            ? body?.RefreshToken
            : Request.Cookies["refreshToken"];

        if (string.IsNullOrEmpty(refreshToken))
        {
            return Unauthorized(new ProblemDetails
            {
                Title  = "Authentication Failed",
                Detail = "Refresh token is missing."
            });
        }

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        var userAgent = Request.Headers.UserAgent.ToString();

        var command = new RefreshTokenCommand(
            RefreshToken: refreshToken,
            IpAddress:    ipAddress,
            UserAgent:    userAgent);

        var result = await _mediator.Send(command, cancellationToken);

        if (!isMobile) SetRefreshTokenCookie(result.RefreshToken, result.RefreshTokenExpiresAt);

        return Ok(new AuthResponse(
            AccessToken:          result.AccessToken,
            TokenType:            result.TokenType,
            ExpiresIn:            result.ExpiresIn,
            RefreshToken:         isMobile ? result.RefreshToken : string.Empty,
            RefreshTokenExpiresAt: result.RefreshTokenExpiresAt,
            User:                 result.User));
    }

    /// <summary>
    /// Revoke the current refresh token (logout).
    /// Clears the httpOnly cookie for web clients.
    /// </summary>
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout(
        [FromBody] LogoutRequest? body,
        CancellationToken cancellationToken)
    {
        var isMobile = IsMobileClient();
        var refreshToken = isMobile
            ? body?.RefreshToken
            : Request.Cookies["refreshToken"];

        if (string.IsNullOrEmpty(refreshToken))
        {
            // Idempotent logout — if there's no token, the user is already logged out.
            return NoContent();
        }

        var command = new LogoutCommand(RefreshToken: refreshToken);
        await _mediator.Send(command, cancellationToken);

        // Clear cookie for web clients
        if (!isMobile)
        {
            Response.Cookies.Delete("refreshToken", new CookieOptions
            {
                HttpOnly = true,
                Secure   = true,
                SameSite = SameSiteMode.Strict,
                Path     = "/api/v1/auth"
            });
        }

        return NoContent();
    }

    /// <summary>
    /// Returns the authenticated user's claims from the JWT.
    /// No DB call — claims are embedded in the token.
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(UserClaimsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult GetCurrentUser()
    {
        var userId        = User.FindFirst("uid")?.Value;
        var email         = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;
        var role          = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
        var emailVerified = User.FindFirst("email_verified")?.Value == "true";

        if (userId is null || email is null || role is null)
        {
            return Unauthorized();
        }

        // NOTE: FirstName/LastName are not embedded in the JWT claims to keep
        // tokens small. The Expo app should read them from the login/register
        // response and store them in Zustand. This endpoint is for validating
        // the JWT and getting the essential identity claims.
        return Ok(new UserClaimsDto(
            UserId:          Guid.Parse(userId),
            Email:           email,
            Role:            role,
            FirstName:       string.Empty,
            LastName:        string.Empty,
            IsEmailVerified: emailVerified));
    }

    // -------------------------------------------------------------------------
    // Helpers
    // -------------------------------------------------------------------------

    private bool IsMobileClient()
        => Request.Headers.TryGetValue(MobileClientHeader, out var val)
           && val.ToString().Equals(MobileClientValue, StringComparison.OrdinalIgnoreCase);

    private void SetRefreshTokenCookie(string refreshToken, DateTime expiresAt)
    {
        Response.Cookies.Append("refreshToken", refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure   = true,
            SameSite = SameSiteMode.Strict,
            Expires  = expiresAt,
            Path     = "/api/v1/auth"
        });
    }
}
