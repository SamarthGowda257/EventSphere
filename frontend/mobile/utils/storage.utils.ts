// Secure wrapper around expo-secure-store.
// All token I/O goes through this file — not scattered across the app.

import * as SecureStore from 'expo-secure-store';

const KEYS = {
  ACCESS_TOKEN:  'es_access_token',
  REFRESH_TOKEN: 'es_refresh_token',
  USER:          'es_user_profile',
} as const;

export const storage = {
  // ── Access Token ────────────────────────────────────────────────────────────
  async getAccessToken(): Promise<string | null> {
    return SecureStore.getItemAsync(KEYS.ACCESS_TOKEN);
  },
  async setAccessToken(token: string): Promise<void> {
    await SecureStore.setItemAsync(KEYS.ACCESS_TOKEN, token);
  },
  async removeAccessToken(): Promise<void> {
    await SecureStore.deleteItemAsync(KEYS.ACCESS_TOKEN);
  },

  // ── Refresh Token ───────────────────────────────────────────────────────────
  async getRefreshToken(): Promise<string | null> {
    return SecureStore.getItemAsync(KEYS.REFRESH_TOKEN);
  },
  async setRefreshToken(token: string): Promise<void> {
    await SecureStore.setItemAsync(KEYS.REFRESH_TOKEN, token);
  },
  async removeRefreshToken(): Promise<void> {
    await SecureStore.deleteItemAsync(KEYS.REFRESH_TOKEN);
  },

  // ── User Profile ─────────────────────────────────────────────────────────
  async getUser<T>(): Promise<T | null> {
    const raw = await SecureStore.getItemAsync(KEYS.USER);
    if (!raw) return null;
    try { return JSON.parse(raw) as T; } catch { return null; }
  },
  async setUser<T>(user: T): Promise<void> {
    await SecureStore.setItemAsync(KEYS.USER, JSON.stringify(user));
  },
  async removeUser(): Promise<void> {
    await SecureStore.deleteItemAsync(KEYS.USER);
  },

  // ── Full Logout ──────────────────────────────────────────────────────────
  async clearAll(): Promise<void> {
    await Promise.all([
      SecureStore.deleteItemAsync(KEYS.ACCESS_TOKEN),
      SecureStore.deleteItemAsync(KEYS.REFRESH_TOKEN),
      SecureStore.deleteItemAsync(KEYS.USER),
    ]);
  },
};
