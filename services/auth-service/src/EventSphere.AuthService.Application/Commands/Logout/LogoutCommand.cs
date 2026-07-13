using MediatR;

namespace EventSphere.AuthService.Application.Commands.Logout;

/// <summary>
/// LogoutCommand — revokes a single refresh token by its raw value.
/// The token is hashed before lookup so we never store or process raw tokens.
/// Returns Unit (void) — logout has no meaningful return value.
/// </summary>
public record LogoutCommand(string RefreshToken) : IRequest<Unit>;
