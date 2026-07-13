using EventSphere.AuthService.Application.DTOs;
using MediatR;

namespace EventSphere.AuthService.Application.Commands.RefreshToken;

/// <summary>
/// RefreshTokenCommand — a CQRS Command for refreshing an expired access token.
/// Takes the raw refresh token string and returns new tokens.
/// </summary>
public record RefreshTokenCommand(
    string RefreshToken,
    string? IpAddress,
    string? UserAgent) : IRequest<AuthResponse>;
