using EventSphere.AuthService.Domain.Entities;

namespace EventSphere.AuthService.Domain.Interfaces;

/// <summary>
/// Repository interface — defined in Domain, implemented in Infrastructure.
///
/// Why the Repository Pattern here?
/// We use it for the Auth aggregate because:
/// 1. The User aggregate has complex invariants (refresh token limits)
/// 2. Unit testing requires a fake implementation — interface enables this
/// 3. It abstracts the persistence mechanism (today EF Core, tomorrow Dapper)
///
/// NOT every entity needs a repository. Simple lookups can go directly
/// through IQueryable / DbContext in the Application layer.
/// </summary>
public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetByRefreshTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
    Task UpdateAsync(User user, CancellationToken cancellationToken = default);
}

/// <summary>
/// Unit of Work — coordinates transactions across repositories.
///
/// When saving a User with RefreshTokens, both must be in the same transaction.
/// UoW pattern ensures this without repositories knowing about each other.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
