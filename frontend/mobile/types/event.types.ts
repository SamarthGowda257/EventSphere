// ── Event Types ──────────────────────────────────────────────────────────────

export type EventStatus = 'Draft' | 'Published' | 'Cancelled' | 'Completed';

export interface Event {
  id: string;
  title: string;
  description: string;
  categoryId: string;
  categoryName: string;
  categoryIcon: string;
  categoryColor: string;
  venue: string;
  city: string;
  latitude: number;
  longitude: number;
  startTime: string; // ISO 8601
  endTime: string;
  price: number;
  capacity: number;
  remainingSeats: number;
  organizerId: string;
  imageUrl?: string;
  status: number; // mapped to enum
  statusName: EventStatus;
  isFeatured: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface EventSummary {
  id: string;
  title: string;
  city: string;
  startTime: string;
  price: number;
  remainingSeats: number;
  imageUrl?: string;
  status: number;
  statusName: EventStatus;
  isFeatured: boolean;
  categoryName: string;
  categoryIcon: string;
  categoryColor: string;
}

export interface Category {
  id: string;
  name: string;
  icon: string;
  color: string;
}

// ── Pagination ───────────────────────────────────────────────────────────────

export interface PaginatedResponse<T> {
  items: T[]; // Maps to C# PagedResponse.Items
  currentPage: number;
  pageSize: number;
  totalItems: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface SearchFilters {
  query?: string;
  categoryId?: string;
  city?: string;
  minPrice?: number;
  maxPrice?: number;
  startDate?: string;
  endDate?: string;
  sortBy?: string; // newest | oldest | price_asc | price_desc | soonest
  page?: number;
  pageSize?: number;
}

// ── Requests ─────────────────────────────────────────────────────────────────

export interface CreateEventRequest {
  title: string;
  description: string;
  venue: string;
  city: string;
  categoryId: string;
  startsAt: string; // ISO 8601
  endsAt: string;
  capacity: number;
  price: number;
  imageUrl?: string;
}

