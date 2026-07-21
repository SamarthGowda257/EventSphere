using AutoMapper;
using EventSphere.EventService.Application.DTOs;
using EventSphere.EventService.Domain.Entities;
using EventSphere.EventService.Domain.Enums;
using EventSphere.EventService.Domain.Exceptions;
using EventSphere.EventService.Domain.Interfaces;
using MediatR;

namespace EventSphere.EventService.Application.Queries;

// ── Get Event By Id ───────────────────────────────────────────────────────────

public sealed record GetEventByIdQuery(Guid Id) : IRequest<EventResponse>;

public sealed class GetEventByIdQueryHandler : IRequestHandler<GetEventByIdQuery, EventResponse>
{
    private readonly IEventRepository    _events;
    private readonly ICategoryRepository _categories;
    private readonly IMapper             _mapper;

    public GetEventByIdQueryHandler(IEventRepository events, ICategoryRepository categories, IMapper mapper)
    {
        _events     = events;
        _categories = categories;
        _mapper     = mapper;
    }

    public async Task<EventResponse> Handle(GetEventByIdQuery request, CancellationToken cancellationToken)
    {
        var @event = await _events.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Event), request.Id);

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

// ── Search Events ─────────────────────────────────────────────────────────────

public sealed record SearchEventsQuery(SearchEventsRequest Request) : IRequest<PagedResponse<EventSummaryResponse>>;

public sealed class SearchEventsQueryHandler : IRequestHandler<SearchEventsQuery, PagedResponse<EventSummaryResponse>>
{
    private readonly IEventRepository _events;
    private readonly IMapper          _mapper;

    public SearchEventsQueryHandler(IEventRepository events, IMapper mapper)
    {
        _events = events;
        _mapper = mapper;
    }

    public async Task<PagedResponse<EventSummaryResponse>> Handle(SearchEventsQuery query, CancellationToken cancellationToken)
    {
        var req = query.Request;

        var (items, totalCount) = await _events.SearchAsync(
            query:      req.Query,
            categoryId: req.CategoryId,
            city:       req.City,
            minPrice:   req.MinPrice,
            maxPrice:   req.MaxPrice,
            startDate:  req.StartDate,
            endDate:    req.EndDate,
            sortBy:     req.SortBy,
            page:       req.Page,
            pageSize:   req.PageSize,
            cancellationToken);

        var dtos = _mapper.Map<IReadOnlyList<EventSummaryResponse>>(items);

        return PagedResponse<EventSummaryResponse>.Create(dtos, req.Page, req.PageSize, totalCount);
    }
}

// ── Get Featured Events ────────────────────────────────────────────────────────

public sealed record GetFeaturedEventsQuery(int MaxResults = 10) : IRequest<IReadOnlyList<EventSummaryResponse>>;

public sealed class GetFeaturedEventsQueryHandler : IRequestHandler<GetFeaturedEventsQuery, IReadOnlyList<EventSummaryResponse>>
{
    private readonly IEventRepository _events;
    private readonly IMapper          _mapper;

    public GetFeaturedEventsQueryHandler(IEventRepository events, IMapper mapper)
    {
        _events = events;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<EventSummaryResponse>> Handle(GetFeaturedEventsQuery request, CancellationToken cancellationToken)
    {
        var items = await _events.GetFeaturedAsync(request.MaxResults, cancellationToken);
        return _mapper.Map<IReadOnlyList<EventSummaryResponse>>(items);
    }
}

// ── Get Categories ────────────────────────────────────────────────────────────

public sealed record GetCategoriesQuery() : IRequest<IReadOnlyList<CategoryResponse>>;

public sealed class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, IReadOnlyList<CategoryResponse>>
{
    private readonly ICategoryRepository _categories;
    private readonly IMapper             _mapper;

    public GetCategoriesQueryHandler(ICategoryRepository categories, IMapper mapper)
    {
        _categories = categories;
        _mapper     = mapper;
    }

    public async Task<IReadOnlyList<CategoryResponse>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await _categories.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<CategoryResponse>>(categories);
    }
}
