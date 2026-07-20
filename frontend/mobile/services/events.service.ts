import type { Event, EventSummary, PaginatedResponse, SearchFilters } from '@/types/event.types';
import { MOCK_EVENTS, MOCK_FEATURED_EVENTS, MOCK_TRENDING_EVENTS } from './mock/events.mock';
import { apiClient } from './api.client';

const USE_MOCK = true;

// ── Real API Calls ────────────────────────────────────────────────────────────
const realGetFeaturedEvents = async (): Promise<EventSummary[]> => {
  const res = await apiClient.get<EventSummary[]>('/api/v1/events/featured');
  return res.data;
};

const realGetTrendingEvents = async (): Promise<EventSummary[]> => {
  const res = await apiClient.get<EventSummary[]>('/api/v1/events/trending');
  return res.data;
};

const realGetEventDetail = async (id: string): Promise<Event> => {
  const res = await apiClient.get<Event>(`/api/v1/events/${id}`);
  return res.data;
};

const realSearchEvents = async (filters: SearchFilters): Promise<PaginatedResponse<EventSummary>> => {
  const res = await apiClient.get<PaginatedResponse<EventSummary>>('/api/v1/events', { params: filters });
  return res.data;
};

// ── Mock API Calls ────────────────────────────────────────────────────────────
const delay = (ms: number) => new Promise((r) => setTimeout(r, ms));

const mockGetFeaturedEvents = async (): Promise<EventSummary[]> => {
  await delay(600);
  return MOCK_FEATURED_EVENTS;
};

const mockGetTrendingEvents = async (): Promise<EventSummary[]> => {
  await delay(400);
  return MOCK_TRENDING_EVENTS;
};

const mockGetEventDetail = async (id: string): Promise<Event> => {
  await delay(500);
  const event = MOCK_EVENTS.find((e) => e.id === id);
  if (!event) throw new Error(`Event ${id} not found`);
  return event;
};

const mockSearchEvents = async (filters: SearchFilters): Promise<PaginatedResponse<EventSummary>> => {
  await delay(700);
  let results = [...MOCK_FEATURED_EVENTS, ...MOCK_TRENDING_EVENTS];
  
  if (filters.query) {
    const q = filters.query.toLowerCase();
    results = results.filter(
      (e) => e.title.toLowerCase().includes(q) || e.venue.city.toLowerCase().includes(q)
    );
  }
  if (filters.category) {
    results = results.filter((e) => e.category === filters.category);
  }
  
  return {
    data:       results.slice(0, filters.pageSize ?? 10),
    total:      results.length,
    page:       filters.page ?? 1,
    pageSize:   filters.pageSize ?? 10,
    totalPages: Math.ceil(results.length / (filters.pageSize ?? 10)),
  };
};

// ── Exported Service ──────────────────────────────────────────────────────────
export const eventsService = {
  getFeaturedEvents: USE_MOCK ? mockGetFeaturedEvents : realGetFeaturedEvents,
  getTrendingEvents: USE_MOCK ? mockGetTrendingEvents : realGetTrendingEvents,
  getEventDetail:    USE_MOCK ? mockGetEventDetail    : realGetEventDetail,
  searchEvents:      USE_MOCK ? mockSearchEvents      : realSearchEvents,
};
