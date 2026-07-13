using EventSphere.AuthService.Application.DTOs;
using EventSphere.AuthService.Application.Interfaces;
using EventSphere.AuthService.Domain;
using EventSphere.AuthService.Domain.Entities;
using EventSphere.AuthService.Domain.Exceptions;
using EventSphere.AuthService.Domain.Interfaces;
using RefreshTokenEntity = EventSphere.AuthService.Domain.Entities.RefreshToken;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EventSphere.AuthService.Application.Commands.Register;

/// <summary>
/// RegisterCommandHandler — orchestrates the user registration use case.
///
/// This class is the APPLICATION layer. It knows WHAT needs to happen
/// (business workflow) but delegates HOW to domain and infrastructure:
///
/// Workflow:
/// 1. Check if email already exists (guard clause)
/// 2. Hash the password (delegated to IPasswordHasher — infrastructure concern)
/// 3. Create the User aggregate (domain logic — invariants enforced in entity)
/// 4. Persist via repository
/// 5. Generate JWT + refresh token
/// 6. Dispatch domain events (UserRegisteredEvent → Service Bus publisher)
/// 7. Return AuthResponse
///
/// Notice: No EF Core, no ASP.NET, no SQL here. Pure orchestration.
/// </summary>
public sealed class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IDomainEventDispatcher _domainEventDispatcher;
    private readonly ILogger<RegisterCommandHandler> _logger;

    public RegisterCommandHandler(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IDomainEventDispatcher domainEventDispatcher,
        ILogger<RegisterCommandHandler> logger)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _domainEventDispatcher = domainEventDispatcher;
        _logger = logger;
    }

    public async Task<AuthResponse> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Processing registration for email: {Email}", request.Email);

        // Guard — prevent duplicate registrations
        // Note: We normalize email before checking (domain responsibility)
        var emailNormalized = request.Email.Trim().ToLowerInvariant();

        if (await _userRepository.ExistsByEmailAsync(emailNormalized, cancellationToken))
        {
            // Important: Same exception for "email exists" as for other validation failures.
            // Never reveal whether an email is registered — user enumeration attack prevention.
            throw new DomainException(
                "Registration failed. Please check your details and try again.",
                "REGISTRATION_FAILED");
        }

        // Hash password — infrastructure concern, abstracted behind interface
        var passwordHash = _passwordHasher.Hash(request.Password);

        // Create aggregate — domain enforces its own invariants
        var user = User.Create(emailNormalized, passwordHash, request.Role, request.FirstName, request.LastName);

        // Generate tokens
        var (accessToken, accessTokenExpiry) = _tokenService.GenerateAccessToken(user);
        var rawRefreshToken = _tokenService.GenerateRefreshTokenValue();
        var refreshTokenHash = _tokenService.HashToken(rawRefreshToken);

        var refreshToken = RefreshTokenEntity.Create(
            userId: user.Id,
            tokenHash: refreshTokenHash,
            ipAddress: null,  // Will be populated by API layer in Phase 2
            userAgent: null);

        user.AddRefreshToken(refreshToken);

        // Persist
        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("User registered successfully. UserId: {UserId}", user.Id);

        // Dispatch domain events AFTER successful persistence
        // UserRegisteredEvent will publish integration event to Service Bus
        await _domainEventDispatcher.DispatchAsync(user.DomainEvents, cancellationToken);
        user.ClearDomainEvents();

        return new AuthResponse(
            AccessToken: accessToken,
            TokenType: "Bearer",
            ExpiresIn: (int)(accessTokenExpiry - DateTime.UtcNow).TotalSeconds,
            RefreshToken: rawRefreshToken,  // Raw token only returned once — never stored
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
