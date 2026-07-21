namespace EventSphere.EventService.Domain.Enums;

/// <summary>
/// Lifecycle states for an Event.
///
/// Draft     → Organizer is still setting up the event (not visible to public).
/// Published → Event is live and bookings can be made.
/// Cancelled → Organizer cancelled. No new bookings; existing bookings need refunds.
/// Completed → Event date has passed. Read-only historical record.
/// </summary>
public enum EventStatus
{
    Draft     = 0,
    Published = 1,
    Cancelled = 2,
    Completed = 3
}
