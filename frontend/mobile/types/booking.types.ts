export interface Booking {
  id: string;
  eventId: string;
  eventTitle: string;
  eventPosterUrl: string;
  eventDate: string;
  venueCity: string;
  venueName: string;
  tickets: BookedTicket[];
  totalAmount: number;
  currency: string;
  status: BookingStatus;
  bookingReference: string;
  qrCodeData: string;
  bookedAt: string;
}

export type BookingStatus =
  | 'pending'
  | 'confirmed'
  | 'cancelled'
  | 'refunded'
  | 'used';

export interface BookedTicket {
  id: string;
  seatId?: string;
  seatLabel?: string;
  ticketTypeName: string;
  price: number;
}

export interface CreateBookingRequest {
  eventId: string;
  seatIds?: string[];
  ticketTypeId: string;
  quantity: number;
  promoCode?: string;
}

export interface OrderSummary {
  subtotal: number;
  serviceFee: number;
  discount: number;
  total: number;
  currency: string;
  promoApplied?: string;
}

export interface Notification {
  id: string;
  type: 'booking' | 'reminder' | 'promo' | 'system';
  title: string;
  body: string;
  isRead: boolean;
  createdAt: string;
  data?: Record<string, string>;
}
