namespace EventSphere.AuthService.Domain.Exceptions;

/// <summary>
/// Base exception for domain rule violations.
///
/// Why a custom exception type?
/// - Allows the API layer to distinguish domain errors (400 Bad Request)
///   from infrastructure errors (500 Internal Server Error)
/// - Provides structured error information for logging
/// - Never exposed raw to the client — middleware maps it to ProblemDetails
/// </summary>
public class DomainException : Exception
{
    public string Code { get; }

    public DomainException(string message, string code = "DOMAIN_ERROR")
        : base(message)
    {
        Code = code;
    }
}

/// <summary>
/// Thrown when an entity is not found.
/// Maps to 404 Not Found at the API layer.
/// </summary>
public class NotFoundException : DomainException
{
    public NotFoundException(string entityName, object key)
        : base($"{entityName} with identifier '{key}' was not found.", "NOT_FOUND")
    {
    }
}

/// <summary>
/// Thrown when an operation is forbidden for the current user.
/// Maps to 403 Forbidden at the API layer.
/// </summary>
public class ForbiddenException : DomainException
{
    public ForbiddenException(string message = "Access denied.")
        : base(message, "FORBIDDEN")
    {
    }
}

/// <summary>
/// Thrown on authentication failures (invalid credentials, locked account).
/// Maps to 401 Unauthorized. Note: NEVER reveal whether the email exists.
/// </summary>
public class AuthenticationException : DomainException
{
    public AuthenticationException(string message = "Invalid credentials.")
        : base(message, "AUTHENTICATION_FAILED")
    {
    }
}
