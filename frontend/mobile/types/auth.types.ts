// ── Auth Types ───────────────────────────────────────────────────────────────

export type UserRole = 'Customer' | 'Organizer' | 'Admin';

export interface UserProfile {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  phone?: string;
  avatarUrl?: string;
  role: UserRole;
  isEmailVerified: boolean;
  createdAt: string;
}

export interface AuthTokens {
  accessToken: string;
  tokenType: string;
  expiresIn: number;
  // Refresh token is stored in httpOnly cookie on web.
  // For mobile (React Native), we receive it in the body and store in SecureStore.
  refreshToken?: string;
  refreshTokenExpiresAt: string;
}

export interface AuthSession {
  user: UserProfile;
  tokens: AuthTokens;
}

// ── Request/Response DTOs ────────────────────────────────────────────────────

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  role?: UserRole;
}

export interface ForgotPasswordRequest {
  email: string;
}

export interface AuthResponse {
  accessToken: string;
  tokenType: string;
  expiresIn: number;
  refreshToken: string;
  refreshTokenExpiresAt: string;
  user: {
    userId: string;
    email: string;
    role: string;
    firstName: string;
    lastName: string;
    isEmailVerified: boolean;
  };
}
