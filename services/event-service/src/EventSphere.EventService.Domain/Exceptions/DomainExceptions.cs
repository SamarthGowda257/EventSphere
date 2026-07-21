namespace EventSphere.EventService.Domain.Exceptions;

/// <summary>Base domain exception — always maps to 400 Bad Request.</summary>
public class DomainException : Exception
{
    public string Code { get; }

    public DomainException(string message, string code = "DOMAIN_ERROR")
        : base(message)
    {
        Code = code;
    }
}

/// <summary>Resource not found — maps to 404 Not Found.</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string resourceName, object id)
        : base($"{resourceName} with id '{id}' was not found.") { }
}

/// <summary>Authorization failure — maps to 403 Forbidden.</summary>
public class ForbiddenException : Exception
{
    public ForbiddenException(string message = "You do not have permission to perform this action.")
        : base(message) { }
}
