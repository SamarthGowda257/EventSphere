using EventSphere.AuthService.Application.DTOs;
using EventSphere.AuthService.Application.Interfaces;
using EventSphere.AuthService.Domain.Entities;
using EventSphere.AuthService.Domain.Exceptions;
using EventSphere.AuthService.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EventSphere.AuthService.Application.Commands.RefreshToken;

public sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;
    private readonly ILogger<RefreshTokenCommandHandler> _logger;

    public RefreshTokenCommandHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        ITokenService tokenService,
        ILogger<RefreshTokenCommandHandler> logger)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
        _logger = logger;
    }

    public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            throw new AuthenticationException("Invalid token.");
        }

        // We stored the HASH of the token, so we must hash the incoming token to find it
        var tokenHashToFind = _tokenService.HashToken(request.RefreshToken);

        // Fetch user by this active token hash.
        // NOTE: Our UserRepository needs a method for this, or we can use a RefreshTokenRepository.
        // Since RefreshToken is an owned entity of User aggregate, IUserRepository should have a method to get user by refresh token hash.
        var user = await _userRepository.GetByRefreshTokenHashAsync(tokenHashToFind, cancellationToken);

        if (user is null)
        {
            _logger.LogWarning("Refresh token attempt with invalid or revoked token.");
            throw new AuthenticationException("Invalid token.");
        }

        if (!user.IsActive)
        {
            _logger.LogWarning("Refresh token attempt for deactivated user: {UserId}", user.Id);
            throw new AuthenticationException("Account is deactivated.");
        }

        var existingToken = user.RefreshTokens.FirstOrDefault(t => t.TokenHash == tokenHashToFind);
        if (existingToken is null || !existingToken.IsActive())
        {
            _logger.LogWarning("Refresh token attempt with expired/revoked token for user: {UserId}", user.Id);
            throw new AuthenticationException("Invalid token.");
        }

        // Token rotation: Revoke the old token
        var newRawRefreshToken = _tokenService.GenerateRefreshTokenValue();
        var newRefreshTokenHash = _tokenService.HashToken(newRawRefreshToken);

        existingToken.Revoke("Token rotated", newRefreshTokenHash);

        // Create new token
        var newRefreshToken = Domain.Entities.RefreshToken.Create(
            userId: user.Id,
            tokenHash: newRefreshTokenHash,
            ipAddress: request.IpAddress,
            userAgent: request.UserAgent);

        user.AddRefreshToken(newRefreshToken);

        // Update DB
        await _userRepository.UpdateAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Token refreshed successfully for user: {UserId}", user.Id);

        var (accessToken, accessTokenExpiry) = _tokenService.GenerateAccessToken(user);

        return new AuthResponse(
            AccessToken: accessToken,
            TokenType: "Bearer",
            ExpiresIn: (int)(accessTokenExpiry - DateTime.UtcNow).TotalSeconds,
            RefreshToken: newRawRefreshToken,
            RefreshTokenExpiresAt: newRefreshToken.ExpiresAt,
            User: new UserClaimsDto(
                UserId: user.Id,
                Email: user.Email,
                Role: user.Role,
                FirstName: user.FirstName,
                LastName: user.LastName,
                IsEmailVerified: user.IsEmailVerified));
    }
}
