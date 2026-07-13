namespace EventSphere.AuthService.Domain;

/// <summary>
/// Strongly-typed role constants.
///
/// Why not an enum?
/// - Enums don't serialize cleanly to strings in JWT claims
/// - Enums make future extension (e.g., from DB) harder
/// - String constants with a validator give the same type safety
///
/// In production, roles might come from a database (RBAC system).
/// This static class is a pragmatic starting point.
/// </summary>
public static class UserRole
{
    public const string Customer = "Customer";
    public const string Organizer = "Organizer";
    public const string Admin = "Admin";

    private static readonly HashSet<string> _validRoles = new(StringComparer.OrdinalIgnoreCase)
    {
        Customer,
        Organizer,
        Admin
    };

    public static bool IsValid(string role) => _validRoles.Contains(role);

    public static IReadOnlyCollection<string> All => _validRoles;
}
