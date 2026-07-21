import type { Event, EventSummary, PaginatedResponse, SearchFilters, CreateEventRequest } from '@/types/event.types';
import { apiClient } from './api.client';

export const eventsService = {
  getFeaturedEvents: async (): Promise<EventSummary[]> => {
    const res = await apiClient.get<EventSummary[]>('/api/v1/events/featured');
    return res.data;
  },

  getTrendingEvents: async (): Promise<EventSummary[]> => {
    // Our backend currently doesn't have a /trending endpoint, so we fallback to a sorted search
    const res = await apiClient.get<PaginatedResponse<EventSummary>>('/api/v1/events/search', {
      params: { sortBy: 'newest', pageSize: 10 }
    });
    return res.data.items;
  },

  getEventDetail: async (id: string): Promise<Event> => {
    const res = await apiClient.get<Event>(`/api/v1/events/${id}`);
    return res.data;
  },

  searchEvents: async (filters: SearchFilters): Promise<PaginatedResponse<EventSummary>> => {
    const res = await apiClient.get<PaginatedResponse<EventSummary>>('/api/v1/events/search', { params: filters });
    return res.data;
  },

  createEvent: async (data: CreateEventRequest): Promise<Event> => {
    const res = await apiClient.post<Event>('/api/v1/events', data);
    return res.data;
  }
};
