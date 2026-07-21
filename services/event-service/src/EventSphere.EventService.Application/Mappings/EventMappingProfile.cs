using AutoMapper;
using EventSphere.EventService.Application.DTOs;
using EventSphere.EventService.Domain.Entities;

namespace EventSphere.EventService.Application.Mappings;

public sealed class EventMappingProfile : Profile
{
    public EventMappingProfile()
    {
        CreateMap<Event, EventResponse>()
            .ForMember(d => d.CategoryName,  o => o.MapFrom(s => s.Category != null ? s.Category.Name  : string.Empty))
            .ForMember(d => d.CategoryIcon,  o => o.MapFrom(s => s.Category != null ? s.Category.Icon  : string.Empty))
            .ForMember(d => d.CategoryColor, o => o.MapFrom(s => s.Category != null ? s.Category.Color : string.Empty))
            .ForMember(d => d.StatusName,    o => o.MapFrom(s => s.Status.ToString()));

        CreateMap<Event, EventSummaryResponse>()
            .ForMember(d => d.CategoryName,  o => o.MapFrom(s => s.Category != null ? s.Category.Name  : string.Empty))
            .ForMember(d => d.CategoryIcon,  o => o.MapFrom(s => s.Category != null ? s.Category.Icon  : string.Empty))
            .ForMember(d => d.CategoryColor, o => o.MapFrom(s => s.Category != null ? s.Category.Color : string.Empty))
            .ForMember(d => d.StatusName,    o => o.MapFrom(s => s.Status.ToString()));

        CreateMap<Category, CategoryResponse>();
    }
}
