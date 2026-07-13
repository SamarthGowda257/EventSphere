namespace EventSphere.AuthService.Domain.ValueObjects;

/// <summary>
/// Email Value Object — immutable, self-validating.
///
/// Why a Value Object and not just a string?
/// - Encapsulates validation logic — no "if string.IsNullOrEmpty(email)" scattered everywhere
/// - Two Emails with the same value are equal (value equality, not reference equality)
/// - Makes the domain model more expressive: Create(Email email) is clearer than Create(string email)
/// - Normalization (lowercase, trim) happens once, in one place
/// </summary>
public sealed class Email : IEquatable<Email>
{
    public string Value { get; }

    private Email(string value) => Value = value;

    public static Email Create(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new Exceptions.DomainException("Email cannot be empty.");

        var normalized = email.Trim().ToLowerInvariant();

        // Basic RFC 5322 structure check — full regex validation belongs in the API layer
        if (!normalized.Contains('@') || normalized.Length > 254)
            throw new Exceptions.DomainException($"'{email}' is not a valid email address.");

        return new Email(normalized);
    }

    // Value equality — two Emails are equal if their values are equal
    public bool Equals(Email? other) => other is not null && Value == other.Value;
    public override bool Equals(object? obj) => obj is Email email && Equals(email);
    public override int GetHashCode() => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);
    public override string ToString() => Value;

    public static implicit operator string(Email email) => email.Value;
}
