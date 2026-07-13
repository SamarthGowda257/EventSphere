using EventSphere.AuthService.Application.Interfaces;
using EventSphere.AuthService.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EventSphere.AuthService.Application.Commands.Logout;

/// <summary>
/// LogoutCommandHandler — revokes the provided refresh token.
///
/// Design decisions:
/// 1. We hash the incoming token before querying — never compare raw tokens.
/// 2. Logout is IDEMPOTENT — if the token is already revoked or doesn't exist,
///    we return success. Never leak information about token state.
/// 3. No domain event needed for logout in Sprint 1.
/// </summary>
public sealed class LogoutCommandHandler : IRequestHandler<LogoutCommand, Unit>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;
    private readonly ILogger<LogoutCommandHandler> _logger;

    public LogoutCommandHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        ITokenService tokenService,
        ILogger<LogoutCommandHandler> logger)
    {
        _userRepository = userRepository;
        _unitOfWork     = unitOfWork;
        _tokenService   = tokenService;
        _logger         = logger;
    }

    public async Task<Unit> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var tokenHash = _tokenService.HashToken(request.RefreshToken);
        var user      = await _userRepository.GetByRefreshTokenHashAsync(tokenHash, cancellationToken);

        // If user or token not found, log and return — idempotent logout
        if (user is null)
        {
            _logger.LogInformation("Logout attempted with unknown or already-revoked token.");
            return Unit.Value;
        }

        var token = user.RefreshTokens.FirstOrDefault(t => t.TokenHash == tokenHash);

        if (token is null || !token.IsActive())
        {
            _logger.LogInformation("Logout attempted with expired/revoked token. UserId: {UserId}", user.Id);
            return Unit.Value;
        }

        token.Revoke("User logged out");

        await _userRepository.UpdateAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User logged out. UserId: {UserId}", user.Id);

        return Unit.Value;
    }
}
