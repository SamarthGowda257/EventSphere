using AutoMapper;
using EventSphere.EventService.Application.DTOs;
using EventSphere.EventService.Domain.Entities;
using EventSphere.EventService.Domain.Exceptions;
using EventSphere.EventService.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace EventSphere.EventService.Application.Commands;

// ── Create Event ──────────────────────────────────────────────────────────────

public sealed record CreateEventCommand(
    CreateEventRequest Request,
    Guid               OrganizerId
) : IRequest<EventResponse>;

public sealed class CreateEventCommandHandler : IRequestHandler<CreateEventCommand, EventResponse>
{
    private readonly IEventRepository    _events;
    private readonly ICategoryRepository _categories;
    private readonly IUnitOfWork         _uow;
    private readonly IMapper             _mapper;
    private readonly ILogger<CreateEventCommandHandler> _logger;

    public CreateEventCommandHandler(
        IEventRepository    events,
        ICategoryRepository categories,
        IUnitOfWork         uow,
        IMapper             mapper,
        ILogger<CreateEventCommandHandler> logger)
    {
        _events     = events;
        _categories = categories;
        _uow        = uow;
        _mapper     = mapper;
        _logger     = logger;
    }

    public async Task<EventResponse> Handle(CreateEventCommand command, CancellationToken cancellationToken)
    {
        var req = command.Request;

        // Validate category exists
        var category = await _categories.GetByIdAsync(req.CategoryId, cancellationToken)
            ?? throw new NotFoundException(nameof(Category), req.CategoryId);

        var @event = Event.Create(
            title:       req.Title,
            description: req.Description,
            categoryId:  req.CategoryId,
            venue:       req.Venue,
            city:        req.City,
            latitude:    req.Latitude,
            longitude:   req.Longitude,
            startTime:   req.StartTime,
            endTime:     req.EndTime,
            price:       req.Price,
            capacity:    req.Capacity,
            organizerId: command.OrganizerId,
            imageUrl:    req.ImageUrl);

        await _events.CreateAsync(@event, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Event created. EventId: {EventId}, Title: {Title}, OrganizerId: {OrganizerId}",
            @event.Id, @event.Title, command.OrganizerId);

        // Load category for mapping
        var response = _mapper.Map<EventResponse>(@event);
        return response with
        {
            CategoryName  = category.Name,
            CategoryIcon  = category.Icon,
            CategoryColor = category.Color
        };
    }
}

// ── Update Event ──────────────────────────────────────────────────────────────

public sealed record UpdateEventCommand(
    Guid               EventId,
    UpdateEventRequest Request,
    Guid               CurrentUserId,
    string             CurrentUserRole
) : IRequest<EventResponse>;

public sealed class UpdateEventCommandHandler : IRequestHandler<UpdateEventCommand, EventResponse>
{
    private readonly IEventRepository    _events;
    private readonly ICategoryRepository _categories;
    private readonly IUnitOfWork         _uow;
    private readonly IMapper             _mapper;
    private readonly ILogger<UpdateEventCommandHandler> _logger;

    public UpdateEventCommandHandler(
        IEventRepository    events,
        ICategoryRepository categories,
        IUnitOfWork         uow,
        IMapper             mapper,
        ILogger<UpdateEventCommandHandler> logger)
    {
        _events     = events;
        _categories = categories;
        _uow        = uow;
        _mapper     = mapper;
        _logger     = logger;
    }

    public async Task<EventResponse> Handle(UpdateEventCommand command, CancellationToken cancellationToken)
    {
        var @event = await _events.GetByIdAsync(command.EventId, cancellationToken)
            ?? throw new NotFoundException(nameof(Event), command.EventId);

        // Ownership check — Admins bypass; Organizers must own the event
        if (command.CurrentUserRole != "Admin" && @event.OrganizerId != command.CurrentUserId)
            throw new ForbiddenException("You can only update your own events.");

        var req      = command.Request;
        var category = await _categories.GetByIdAsync(req.CategoryId, cancellationToken)
            ?? throw new NotFoundException(nameof(Category), req.CategoryId);

        @event.Update(
            title:       req.Title,
            description: req.Description,
            categoryId:  req.CategoryId,
            venue:       req.Venue,
            city:        req.City,
            latitude:    req.Latitude,
            longitude:   req.Longitude,
            startTime:   req.StartTime,
            endTime:     req.EndTime,
            price:       req.Price,
            capacity:    req.Capacity,
            imageUrl:    req.ImageUrl);

        await _events.UpdateAsync(@event, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Event updated. EventId: {EventId}, UserId: {UserId}",
            @event.Id, command.CurrentUserId);

        var response = _mapper.Map<EventResponse>(@event);
        return response with
        {
            CategoryName  = category.Name,
            CategoryIcon  = category.Icon,
            CategoryColor = category.Color
        };
    }
}

// ── Delete Event ──────────────────────────────────────────────────────────────

public sealed record DeleteEventCommand(
    Guid   EventId,
    Guid   CurrentUserId,
    string CurrentUserRole
) : IRequest;

public sealed class DeleteEventCommandHandler : IRequestHandler<DeleteEventCommand>
{
    private readonly IEventRepository _events;
    private readonly IUnitOfWork      _uow;
    private readonly ILogger<DeleteEventCommandHandler> _logger;

    public DeleteEventCommandHandler(
        IEventRepository events,
        IUnitOfWork      uow,
        ILogger<DeleteEventCommandHandler> logger)
    {
        _events = events;
        _uow    = uow;
        _logger = logger;
    }

    public async Task Handle(DeleteEventCommand command, CancellationToken cancellationToken)
    {
        var @event = await _events.GetByIdAsync(command.EventId, cancellationToken)
            ?? throw new NotFoundException(nameof(Event), command.EventId);

        if (command.CurrentUserRole != "Admin" && @event.OrganizerId != command.CurrentUserId)
            throw new ForbiddenException("You can only delete your own events.");

        await _events.DeleteAsync(command.EventId, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Event deleted. EventId: {EventId}, UserId: {UserId}",
            command.EventId, command.CurrentUserId);
    }
}

// ── Publish Event ──────────────────────────────────────────────────────────────

public sealed record PublishEventCommand(
    Guid   EventId,
    Guid   CurrentUserId,
    string CurrentUserRole
) : IRequest<EventResponse>;

public sealed class PublishEventCommandHandler : IRequestHandler<PublishEventCommand, EventResponse>
{
    private readonly IEventRepository    _events;
    private readonly ICategoryRepository _categories;
    private readonly IUnitOfWork         _uow;
    private readonly IMapper             _mapper;
    private readonly ILogger<PublishEventCommandHandler> _logger;

    public PublishEventCommandHandler(
        IEventRepository    events,
        ICategoryRepository categories,
        IUnitOfWork         uow,
        IMapper             mapper,
        ILogger<PublishEventCommandHandler> logger)
    {
        _events     = events;
        _categories = categories;
        _uow        = uow;
        _mapper     = mapper;
        _logger     = logger;
    }

    public async Task<EventResponse> Handle(PublishEventCommand command, CancellationToken cancellationToken)
    {
        var @event = await _events.GetByIdAsync(command.EventId, cancellationToken)
            ?? throw new NotFoundException(nameof(Event), command.EventId);

        if (command.CurrentUserRole != "Admin" && @event.OrganizerId != command.CurrentUserId)
            throw new ForbiddenException("You can only publish your own events.");

        @event.Publish();
        await _events.UpdateAsync(@event, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Event published. EventId: {EventId}", command.EventId);

        var category = await _categories.GetByIdAsync(@event.CategoryId, cancellationToken);
        var response = _mapper.Map<EventResponse>(@event);
        return response with
        {
            CategoryName  = category?.Name  ?? string.Empty,
            CategoryIcon  = category?.Icon  ?? string.Empty,
            CategoryColor = category?.Color ?? string.Empty
        };
    }
}
