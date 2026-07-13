using EventSphere.AuthService.Application.Commands.Register;
using FluentValidation;

namespace EventSphere.AuthService.Application.Validators;

/// <summary>
/// FluentValidation validator for RegisterCommand.
///
/// Why FluentValidation over Data Annotations?
/// 1. Validation logic stays in Application layer — not scattered across DTOs
/// 2. Richer DSL: Must(), WithMessage(), When(), Custom() etc.
/// 3. Async validation (e.g., checking DB in a validator)
/// 4. Composable — validators can include other validators
/// 5. Better test coverage: validators are pure classes, easily unit tested
///
/// Where does this run?
/// The ValidationBehavior (MediatR pipeline behavior) runs this BEFORE
/// the command handler. If validation fails, the handler never executes.
/// This is the Open/Closed principle: handlers stay clean, validation is separate.
/// </summary>
public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("A valid email address is required.")
            .MaximumLength(254).WithMessage("Email must not exceed 254 characters.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters.")
            .MaximumLength(100).WithMessage("Password must not exceed 100 characters.")
            // NIST SP 800-63B: Require complexity OR length, not both.
            // We require at least 1 uppercase, 1 lowercase, 1 digit for UX.
            .Matches(@"[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches(@"[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches(@"\d").WithMessage("Password must contain at least one digit.");

        RuleFor(x => x.Role)
            .NotEmpty().WithMessage("Role is required.")
            .Must(Domain.UserRole.IsValid)
            .WithMessage($"Role must be one of: {string.Join(", ", Domain.UserRole.All)}");
    }
}
