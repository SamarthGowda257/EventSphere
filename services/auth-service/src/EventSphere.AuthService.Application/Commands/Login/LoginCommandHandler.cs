using EventSphere.AuthService.Application.DTOs;
using EventSphere.AuthService.Application.Interfaces;
using EventSphere.AuthService.Domain.Entities;
using EventSphere.AuthService.Domain.Exceptions;
using EventSphere.AuthService.Domain.Interfaces;
using RefreshTokenEntity = EventSphere.AuthService.Domain.Entities.RefreshToken;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EventSphere.AuthService.Application.Commands.Login;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IDomainEventDispatcher _domainEventDispatcher;
    private readonly ILogger<LoginCommandHandler> _logger;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IDomainEventDispatcher domainEventDispatcher,
        ILogger<LoginCommandHandler> logger)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _domainEventDispatcher = domainEventDispatcher;
        _logger = logger;
    }

    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var emailNormalized = request.Email.Trim().ToLowerInvariant();
        var user = await _userRepository.GetByEmailAsync(emailNormalized, cancellationToken);

        if (user is null)
        {
            // Security: Same generic error message whether user exists or not.
            throw new AuthenticationException("Invalid email or password.");
        }

        if (user.IsLockedOut())
        {
            _logger.LogWarning("Login attempt for locked out account: {UserId}", user.Id);
            throw new AuthenticationException("Account is temporarily locked due to multiple failed login attempts.");
        }

        if (!user.IsActive)
        {
            _logger.LogWarning("Login attempt for deactivated account: {UserId}", user.Id);
            throw new AuthenticationException("Account is deactivated.");
        }

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            user.RecordFailedLogin();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            
            // If the failure locked the account, we need to dispatch the AccountLockedEvent.
            // (Assuming we added it to domain events inside RecordFailedLogin).
            await _domainEventDispatcher.DispatchAsync(user.DomainEvents, cancellationToken);
            user.ClearDomainEvents();

            throw new AuthenticationException("Invalid email or password.");
        }

        user.RecordSuccessfulLogin();

        var (accessToken, accessTokenExpiry) = _tokenService.GenerateAccessToken(user);
        var rawRefreshToken = _tokenService.GenerateRefreshTokenValue();
        var refreshTokenHash = _tokenService.HashToken(rawRefreshToken);

        var refreshToken = RefreshTokenEntity.Create(
            userId: user.Id,
            tokenHash: refreshTokenHash,
            ipAddress: request.IpAddress,
            userAgent: request.UserAgent);

        user.AddRefreshToken(refreshToken);

        await _userRepository.UpdateAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _domainEventDispatcher.DispatchAsync(user.DomainEvents, cancellationToken);
        user.ClearDomainEvents();

        _logger.LogInformation("User logged in successfully. UserId: {UserId}", user.Id);

        return new AuthResponse(
            AccessToken: accessToken,
            TokenType: "Bearer",
            ExpiresIn: (int)(accessTokenExpiry - DateTime.UtcNow).TotalSeconds,
            RefreshToken: rawRefreshToken,
            RefreshTokenExpiresAt: refreshToken.ExpiresAt,
            User: new UserClaimsDto(
                UserId: user.Id,
                Email: user.Email,
                Role: user.Role,
                FirstName: user.FirstName,
                LastName: user.LastName,
                IsEmailVerified: user.IsEmailVerified));
    }
}
