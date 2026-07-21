using EventSphere.EventService.Domain.Enums;
using EventSphere.EventService.Domain.Exceptions;

namespace EventSphere.EventService.Domain.Entities;

/// <summary>
/// Event aggregate root — the core entity of the Event Service.
///
/// Design principles:
/// 1. Private constructor + factory method enforces invariants on creation.
/// 2. All state changes go through domain methods (e.g., Publish, Cancel).
/// 3. No public setters — state only changes through explicit, named operations.
/// 4. RemainingSeats is managed by the domain, not the application layer.
/// </summary>
public sealed class Event
{
    private Event() { }

    public Guid        Id             { get; private set; }
    public string      Title          { get; private set; } = string.Empty;
    public string      Description    { get; private set; } = string.Empty;
    public Guid        CategoryId     { get; private set; }
    public string      Venue          { get; private set; } = string.Empty;
    public string      City           { get; private set; } = string.Empty;
    public double      Latitude       { get; private set; }
    public double      Longitude      { get; private set; }
    public DateTime    StartTime      { get; private set; }
    public DateTime    EndTime        { get; private set; }
    public decimal     Price          { get; private set; }
    public int         Capacity       { get; private set; }
    public int         RemainingSeats { get; private set; }
    public Guid        OrganizerId    { get; private set; }
    public string?     ImageUrl       { get; private set; }
    public EventStatus Status         { get; private set; }
    public bool        IsFeatured     { get; private set; }
    public DateTime    CreatedAt      { get; private set; }
    public DateTime    UpdatedAt      { get; private set; }

    // Navigation property (optional — loaded explicitly when needed)
    public Category? Category { get; private set; }

    /// <summary>
    /// Factory method — the only way to create a valid Event.
    /// </summary>
    public static Event Create(
        string   title,
        string   description,
        Guid     categoryId,
        string   venue,
        string   city,
        double   latitude,
        double   longitude,
        DateTime startTime,
        DateTime endTime,
        decimal  price,
        int      capacity,
        Guid     organizerId,
        string?  imageUrl = null)
    {
        ValidateInvariants(title, description, capacity, price, startTime, endTime, latitude, longitude);

        var now = DateTime.UtcNow;
        return new Event
        {
            Id             = Guid.NewGuid(),
            Title          = title.Trim(),
            Description    = description.Trim(),
            CategoryId     = categoryId,
            Venue          = venue.Trim(),
            City           = city.Trim(),
            Latitude       = latitude,
            Longitude      = longitude,
            StartTime      = startTime,
            EndTime        = endTime,
            Price          = price,
            Capacity       = capacity,
            RemainingSeats = capacity,  // Domain rule: starts fully available
            OrganizerId    = organizerId,
            ImageUrl       = imageUrl,
            Status         = EventStatus.Draft,
            IsFeatured     = false,
            CreatedAt      = now,
            UpdatedAt      = now
        };
    }

    /// <summary>Updates mutable fields. Enforces same invariants as Create.</summary>
    public void Update(
        string   title,
        string   description,
        Guid     categoryId,
        string   venue,
        string   city,
        double   latitude,
        double   longitude,
        DateTime startTime,
        DateTime endTime,
        decimal  price,
        int      capacity,
        string?  imageUrl)
    {
        ValidateInvariants(title, description, capacity, price, startTime, endTime, latitude, longitude);

        // Recalculate remaining seats when capacity changes
        var bookedSeats = Capacity - RemainingSeats;
        if (capacity < bookedSeats)
            throw new DomainException(
                $"Cannot reduce capacity below the number of booked seats ({bookedSeats}).",
                "CAPACITY_TOO_LOW");

        Title          = title.Trim();
        Description    = description.Trim();
        CategoryId     = categoryId;
        Venue          = venue.Trim();
        City           = city.Trim();
        Latitude       = latitude;
        Longitude      = longitude;
        StartTime      = startTime;
        EndTime        = endTime;
        Price          = price;
        Capacity       = capacity;
        RemainingSeats = capacity - bookedSeats;
        ImageUrl       = imageUrl;
        UpdatedAt      = DateTime.UtcNow;
    }

    /// <summary>Transitions event from Draft → Published (visible to all users).</summary>
    public void Publish()
    {
        if (Status != EventStatus.Draft)
            throw new DomainException(
                $"Only Draft events can be published. Current status: {Status}.",
                "INVALID_STATUS_TRANSITION");

        Status    = EventStatus.Published;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>Cancels the event. Triggers refund flow in Booking Service (via domain events).</summary>
    public void Cancel()
    {
        if (Status == EventStatus.Completed)
            throw new DomainException("Completed events cannot be cancelled.", "INVALID_STATUS_TRANSITION");

        if (Status == EventStatus.Cancelled)
            throw new DomainException("Event is already cancelled.", "INVALID_STATUS_TRANSITION");

        Status    = EventStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>Marks the event as Completed (post end-time). Idempotent — safe to call multiple times.</summary>
    public void Complete()
    {
        if (Status == EventStatus.Cancelled)
            throw new DomainException("Cancelled events cannot be completed.", "INVALID_STATUS_TRANSITION");

        Status    = EventStatus.Completed;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>Reserves a seat. Called by Booking Service. Returns false if sold out.</summary>
    public bool ReserveSeat()
    {
        if (Status != EventStatus.Published)
            throw new DomainException("Seats can only be reserved for Published events.", "INVALID_STATUS");

        if (RemainingSeats <= 0)
            return false;

        RemainingSeats--;
        UpdatedAt = DateTime.UtcNow;
        return true;
    }

    /// <summary>Releases a reserved seat (booking cancellation).</summary>
    public void ReleaseSeat()
    {
        if (RemainingSeats < Capacity)
        {
            RemainingSeats++;
            UpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>Marks or unmarks this event as featured (Admin only).</summary>
    public void SetFeatured(bool featured)
    {
        IsFeatured = featured;
        UpdatedAt  = DateTime.UtcNow;
    }

    private static void ValidateInvariants(
        string title, string description, int capacity, decimal price,
        DateTime startTime, DateTime endTime, double latitude, double longitude)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Event title cannot be empty.", "INVALID_TITLE");

        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("Event description cannot be empty.", "INVALID_DESCRIPTION");

        if (capacity <= 0)
            throw new DomainException("Capacity must be greater than zero.", "INVALID_CAPACITY");

        if (price < 0)
            throw new DomainException("Price cannot be negative.", "INVALID_PRICE");

        var startsAtUtc = startTime.Kind == DateTimeKind.Utc ? startTime : DateTime.SpecifyKind(startTime, DateTimeKind.Utc);
        var endsAtUtc = endTime.Kind == DateTimeKind.Utc ? endTime : DateTime.SpecifyKind(endTime, DateTimeKind.Utc);
        var comparisonResult = endsAtUtc <= startsAtUtc;
        var branchTaken = comparisonResult ? "THROW_INVALID_TIMES" : "PASS";

        Console.WriteLine($"[VALIDATION LOG] StartsAt: {startTime:o} | EndsAt: {endTime:o} | StartsAt UTC: {startsAtUtc:o} | EndsAt UTC: {endsAtUtc:o} | Comparison result: {comparisonResult} | Which branch is taken: {branchTaken}");

        if (endTime <= startTime)
            throw new DomainException("End time must be after start time.", "INVALID_TIMES");

        if (latitude < -90 || latitude > 90)
            throw new DomainException("Latitude must be between -90 and 90.", "INVALID_LATITUDE");

        if (longitude < -180 || longitude > 180)
            throw new DomainException("Longitude must be between -180 and 180.", "INVALID_LONGITUDE");
    }
}
