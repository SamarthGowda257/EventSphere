using EventSphere.EventService.Domain.Enums;

namespace EventSphere.EventService.Application.DTOs;

// ── Request DTOs ──────────────────────────────────────────────────────────────

public sealed record CreateEventRequest(
    string   Title,
    string   Description,
    Guid     CategoryId,
    string   Venue,
    string   City,
    double   Latitude,
    double   Longitude,
    DateTime StartTime,
    DateTime EndTime,
    decimal  Price,
    int      Capacity,
    string?  ImageUrl = null
);

public sealed record UpdateEventRequest(
    string   Title,
    string   Description,
    Guid     CategoryId,
    string   Venue,
    string   City,
    double   Latitude,
    double   Longitude,
    DateTime StartTime,
    DateTime EndTime,
    decimal  Price,
    int      Capacity,
    string?  ImageUrl = null
);

public sealed record SearchEventsRequest(
    string?   Query      = null,
    Guid?     CategoryId = null,
    string?   City       = null,
    decimal?  MinPrice   = null,
    decimal?  MaxPrice   = null,
    DateTime? StartDate  = null,
    DateTime? EndDate    = null,
    string?   SortBy     = "newest",   // newest | oldest | price_asc | price_desc | soonest
    int       Page       = 1,
    int       PageSize   = 20
);

// ── Response DTOs ─────────────────────────────────────────────────────────────

/// <summary>Full event detail returned by GET /events/{id}</summary>
public sealed record EventResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; } = default!;
    public string Description { get; init; } = default!;
    public Guid CategoryId { get; init; }
    public string CategoryName { get; init; } = default!;
    public string CategoryIcon { get; init; } = default!;
    public string CategoryColor { get; init; } = default!;
    public string Venue { get; init; } = default!;
    public string City { get; init; } = default!;
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public DateTime StartTime { get; init; }
    public DateTime EndTime { get; init; }
    public decimal Price { get; init; }
    public int Capacity { get; init; }
    public int RemainingSeats { get; init; }
    public Guid OrganizerId { get; init; }
    public string? ImageUrl { get; init; }
    public EventStatus Status { get; init; }
    public string StatusName { get; init; } = default!;
    public bool IsFeatured { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
}

/// <summary>Compact event summary for lists and carousels.</summary>
public sealed record EventSummaryResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; } = default!;
    public string City { get; init; } = default!;
    public DateTime StartTime { get; init; }
    public decimal Price { get; init; }
    public int RemainingSeats { get; init; }
    public string? ImageUrl { get; init; }
    public EventStatus Status { get; init; }
    public string StatusName { get; init; } = default!;
    public bool IsFeatured { get; init; }
    public string CategoryName { get; init; } = default!;
    public string CategoryIcon { get; init; } = default!;
    public string CategoryColor { get; init; } = default!;
}

public sealed record CategoryResponse(
    Guid   Id,
    string Name,
    string Icon,
    string Color
);

// ── Pagination ────────────────────────────────────────────────────────────────

public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int              CurrentPage,
    int              PageSize,
    int              TotalItems,
    int              TotalPages,
    bool             HasNextPage,
    bool             HasPreviousPage
)
{
    public static PagedResponse<T> Create(IReadOnlyList<T> items, int page, int pageSize, int totalCount)
    {
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        return new PagedResponse<T>(
            Items:           items,
            CurrentPage:     page,
            PageSize:        pageSize,
            TotalItems:      totalCount,
            TotalPages:      totalPages,
            HasNextPage:     page < totalPages,
            HasPreviousPage: page > 1
        );
    }
}
