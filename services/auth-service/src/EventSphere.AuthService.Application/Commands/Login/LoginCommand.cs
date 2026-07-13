using EventSphere.AuthService.Application.DTOs;
using MediatR;

namespace EventSphere.AuthService.Application.Commands.Login;

/// <summary>
/// LoginCommand — a CQRS Command for authenticating a user.
/// Returns an AuthResponse containing the JWT access token and user info.
/// </summary>
public record LoginCommand(
    string Email,
    string Password,
    string? IpAddress,
    string? UserAgent) : IRequest<AuthResponse>;
