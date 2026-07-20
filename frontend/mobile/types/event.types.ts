// ── Event Types ──────────────────────────────────────────────────────────────

export type EventCategory =
  | 'music'
  | 'sports'
  | 'comedy'
  | 'theatre'
  | 'tech'
  | 'arts'
  | 'food'
  | 'outdoor';

export type TicketTier = 'general' | 'vip' | 'platinum';

export interface TicketType {
  id: string;
  name: string;
  tier: TicketTier;
  price: number;
  currency: string;
  totalSeats: number;
  availableSeats: number;
  description?: string;
}

export interface Venue {
  id: string;
  name: string;
  address: string;
  city: string;
  country: string;
  latitude: number;
  longitude: number;
  imageUrl?: string;
}

export interface Organizer {
  id: string;
  name: string;
  avatarUrl?: string;
  isVerified: boolean;
  eventsCount: number;
}

export interface Event {
  id: string;
  title: string;
  description: string;
  category: EventCategory;
  posterUrl: string;
  bannerUrl?: string;
  startDate: string;   // ISO 8601
  endDate: string;
  venue: Venue;
  organizer: Organizer;
  ticketTypes: TicketType[];
  isFeatured: boolean;
  isTrending: boolean;
  tags: string[];
  totalSeats: number;
  availableSeats: number;
  minPrice: number;
  maxPrice: number;
  currency: string;
  status: 'upcoming' | 'ongoing' | 'cancelled' | 'sold_out';
}

export interface EventSummary {
  id: string;
  title: string;
  category: EventCategory;
  posterUrl: string;
  startDate: string;
  venue: Pick<Venue, 'name' | 'city'>;
  minPrice: number;
  currency: string;
  status: Event['status'];
  isFeatured: boolean;
  isTrending: boolean;
}

// ── Seat Types ───────────────────────────────────────────────────────────────

export type SeatStatus = 'available' | 'selected' | 'reserved' | 'sold' | 'blocked';

export interface Seat {
  id: string;
  row: string;
  number: number;
  section: string;
  status: SeatStatus;
  ticketTypeId: string;
  price: number;
}

export interface SeatRow {
  label: string;
  seats: Seat[];
}

export interface SeatMap {
  eventId: string;
  sections: {
    id: string;
    label: string;
    rows: SeatRow[];
  }[];
}

// ── Pagination ───────────────────────────────────────────────────────────────

export interface PaginatedResponse<T> {
  data: T[];
  total: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface SearchFilters {
  query?: string;
  category?: EventCategory;
  city?: string;
  dateFrom?: string;
  dateTo?: string;
  priceMin?: number;
  priceMax?: number;
  page?: number;
  pageSize?: number;
}
