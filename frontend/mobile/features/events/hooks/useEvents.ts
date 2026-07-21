import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { eventsService } from '@/services/events.service';
import type { SearchFilters, CreateEventRequest } from '@/types/event.types';

// Query key factory — centralized, avoids string typos
export const eventKeys = {
  all:        () => ['events'] as const,
  featured:   () => ['events', 'featured'] as const,
  trending:   () => ['events', 'trending'] as const,
  detail:     (id: string) => ['events', 'detail', id] as const,
  search:     (filters: SearchFilters) => ['events', 'search', filters] as const,
};

export function useFeaturedEvents() {
  return useQuery({
    queryKey: eventKeys.featured(),
    queryFn:  eventsService.getFeaturedEvents,
    staleTime: 5 * 60 * 1000, // 5 min — featured events don't change often
  });
}

export function useTrendingEvents() {
  return useQuery({
    queryKey: eventKeys.trending(),
    queryFn:  eventsService.getTrendingEvents,
    staleTime: 2 * 60 * 1000,
  });
}

export function useEventDetail(id: string) {
  return useQuery({
    queryKey: eventKeys.detail(id),
    queryFn:  () => eventsService.getEventDetail(id),
    enabled:  !!id,
    staleTime: 2 * 60 * 1000,
  });
}

export function useSearchEvents(filters: SearchFilters) {
  return useQuery({
    queryKey: eventKeys.search(filters),
    queryFn:  () => eventsService.searchEvents(filters),
    enabled:  true,
    staleTime: 30 * 1000, // Search results stale quickly
    placeholderData: (prev) => prev, // Keep previous results while fetching
  });
}

export function useCreateEvent() {
  const queryClient = useQueryClient();
  
  return useMutation({
    mutationFn: (data: CreateEventRequest) => eventsService.createEvent(data),
    onSuccess: () => {
      // Invalidate events so the home/search lists refresh
      queryClient.invalidateQueries({ queryKey: eventKeys.all() });
    },
  });
}
