using EventSphere.AuthService.Application.DTOs;
using MediatR;

namespace EventSphere.AuthService.Application.Commands.Register;

/// <summary>
/// RegisterCommand — a CQRS Command (write operation).
///
/// Commands represent an intent to change state.
/// They return a Result (success or failure), not a domain entity.
///
/// Why IRequest<AuthResponse>?
/// Because registration immediately returns credentials.
/// This is a common pattern — register + auto-login.
/// </summary>
public record RegisterCommand(
    string Email,
    string Password,
    string Role,
    string FirstName,
    string LastName) : IRequest<AuthResponse>;
