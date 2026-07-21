using EventSphere.EventService.Domain.Entities;
using EventSphere.EventService.Domain.Enums;

namespace EventSphere.EventService.Domain.Interfaces;

/// <summary>
/// Repository interface for Event persistence operations.
/// Defined in Domain; implemented in Infrastructure (Dependency Inversion Principle).
/// </summary>
public interface IEventRepository
{
    Task<Event?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Event> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        EventStatus? status         = null,
        Guid?        categoryId     = null,
        string?      city           = null,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<Event> Items, int TotalCount)> SearchAsync(
        string?      query,
        Guid?        categoryId,
        string?      city,
        decimal?     minPrice,
        decimal?     maxPrice,
        DateTime?    startDate,
        DateTime?    endDate,
        string?      sortBy,
        int          page,
        int          pageSize,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Event>> GetFeaturedAsync(int maxResults = 10, CancellationToken cancellationToken = default);

    Task<Event> CreateAsync(Event @event, CancellationToken cancellationToken = default);

    Task UpdateAsync(Event @event, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}

/// <summary>Repository interface for Category reference data.</summary>
public interface ICategoryRepository
{
    Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}

/// <summary>Unit of Work — wraps SaveChangesAsync to coordinate multiple repository operations.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
