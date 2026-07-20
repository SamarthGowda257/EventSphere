import { apiClient } from './api.client';
import { storage } from '@/utils/storage.utils';
import type {
  AuthResponse,
  LoginRequest,
  RegisterRequest,
  ForgotPasswordRequest,
} from '@/types/auth.types';

// ─────────────────────────────────────────────────────────────────────────────
// Auth Service — connects the Expo app to the EventSphere Auth Service API.
//
// All requests carry `X-Client-Type: mobile` so the backend knows to return
// the refresh token in the JSON body (instead of an httpOnly cookie, which
// doesn't persist reliably in Expo Go / React Native native fetch).
//
// Token flow:
//   login/register → receive { accessToken, refreshToken }
//   Store accessToken in Zustand (in-memory only — cleared on app close)
//   Store refreshToken in expo-secure-store (encrypted on-device keychain)
//   On 401 → api.client interceptor auto-refreshes using stored refresh token
//   On logout → POST /logout (revokes server-side) + clear SecureStore
// ─────────────────────────────────────────────────────────────────────────────

const MOBILE_HEADER = { 'X-Client-Type': 'mobile' };

// ── Real API implementations ──────────────────────────────────────────────────

const login = async (data: LoginRequest): Promise<AuthResponse> => {
  const res = await apiClient.post<AuthResponse>('/api/v1/auth/login', data, {
    headers: MOBILE_HEADER,
  });
  const { refreshToken } = res.data;
  if (refreshToken) {
    await storage.setRefreshToken(refreshToken);
  }
  return res.data;
};

const register = async (data: RegisterRequest): Promise<AuthResponse> => {
  const payload = {
    email:     data.email,
    password:  data.password,
    firstName: data.firstName,
    lastName:  data.lastName,
    role:      data.role ?? 'Customer',
  };
  const res = await apiClient.post<AuthResponse>('/api/v1/auth/register', payload, {
    headers: MOBILE_HEADER,
  });
  const { refreshToken } = res.data;
  if (refreshToken) {
    await storage.setRefreshToken(refreshToken);
  }
  return res.data;
};

const refresh = async (): Promise<AuthResponse> => {
  const storedToken = await storage.getRefreshToken();
  if (!storedToken) throw new Error('No refresh token in secure storage');

  const res = await apiClient.post<AuthResponse>(
    '/api/v1/auth/refresh',
    { refreshToken: storedToken },
    { headers: MOBILE_HEADER },
  );
  const { refreshToken } = res.data;
  if (refreshToken) {
    await storage.setRefreshToken(refreshToken);
  }
  return res.data;
};

const logout = async (): Promise<void> => {
  try {
    const storedToken = await storage.getRefreshToken();
    if (storedToken) {
      // Best-effort — revoke the token server-side
      await apiClient.post(
        '/api/v1/auth/logout',
        { refreshToken: storedToken },
        { headers: MOBILE_HEADER },
      );
    }
  } catch {
    // Always clear local tokens even if the server request fails
  } finally {
    await storage.clearAll();
  }
};

const forgotPassword = async (data: ForgotPasswordRequest): Promise<void> => {
  await apiClient.post('/api/v1/auth/forgot-password', data, {
    headers: MOBILE_HEADER,
  });
};

// ── Exported Service ──────────────────────────────────────────────────────────
export const authService = {
  login,
  register,
  refresh,
  logout,
  forgotPassword,
};
