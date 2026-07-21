using EventSphere.EventService.Domain.Entities;
using EventSphere.EventService.Domain.Enums;
using EventSphere.EventService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EventSphere.EventService.Infrastructure.Persistence.Repositories;

public sealed class EventRepository : IEventRepository
{
    private readonly EventDbContext _context;

    public EventRepository(EventDbContext context)
    {
        _context = context;
    }

    public async Task<Event?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Events
            .Include(e => e.Category)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<(IReadOnlyList<Event> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        EventStatus? status = null,
        Guid? categoryId = null,
        string? city = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Events.Include(e => e.Category).AsQueryable();

        if (status.HasValue)
            query = query.Where(e => e.Status == status.Value);

        if (categoryId.HasValue)
            query = query.Where(e => e.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(e => e.City == city);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(e => e.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(IReadOnlyList<Event> Items, int TotalCount)> SearchAsync(
        string? queryStr,
        Guid? categoryId,
        string? city,
        decimal? minPrice,
        decimal? maxPrice,
        DateTime? startDate,
        DateTime? endDate,
        string? sortBy,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        // Only return published events for public search
        var query = _context.Events
            .Include(e => e.Category)
            .Where(e => e.Status == EventStatus.Published)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryStr))
        {
            query = query.Where(e => e.Title.Contains(queryStr) || e.Description.Contains(queryStr));
        }

        if (categoryId.HasValue)
            query = query.Where(e => e.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(e => e.City == city);

        if (minPrice.HasValue)
            query = query.Where(e => e.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(e => e.Price <= maxPrice.Value);

        if (startDate.HasValue)
            query = query.Where(e => e.StartTime >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(e => e.StartTime <= endDate.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        query = sortBy?.ToLowerInvariant() switch
        {
            "oldest"     => query.OrderBy(e => e.CreatedAt),
            "price_asc"  => query.OrderBy(e => e.Price),
            "price_desc" => query.OrderByDescending(e => e.Price),
            "soonest"    => query.OrderBy(e => e.StartTime),
            _            => query.OrderByDescending(e => e.CreatedAt), // newest default
        };

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<Event>> GetFeaturedAsync(int maxResults = 10, CancellationToken cancellationToken = default)
    {
        return await _context.Events
            .Include(e => e.Category)
            .Where(e => e.Status == EventStatus.Published && e.IsFeatured)
            .OrderBy(e => e.StartTime)
            .Take(maxResults)
            .ToListAsync(cancellationToken);
    }

    public async Task<Event> CreateAsync(Event @event, CancellationToken cancellationToken = default)
    {
        await _context.Events.AddAsync(@event, cancellationToken);
        return @event;
    }

    public Task UpdateAsync(Event @event, CancellationToken cancellationToken = default)
    {
        _context.Events.Update(@event);
        return Task.CompletedTask;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var @event = await _context.Events.FindAsync(new object[] { id }, cancellationToken);
        if (@event == null) return false;

        _context.Events.Remove(@event);
        return true;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Events.AnyAsync(e => e.Id == id, cancellationToken);
    }
}
