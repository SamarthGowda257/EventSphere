import { create } from 'zustand';
import type { UserProfile } from '@/types/auth.types';
import { storage } from '@/utils/storage.utils';
import { authService } from '@/services/auth.service';

interface AuthState {
  // Data
  user: UserProfile | null;
  accessToken: string | null;
  isAuthenticated: boolean;
  isInitializing: boolean;

  // Actions
  setSession: (user: UserProfile, accessToken: string, refreshToken: string) => Promise<void>;
  setAccessToken: (token: string) => void;
  logout: () => Promise<void>;
  initializeAuth: () => Promise<void>;
}

export const useAuthStore = create<AuthState>((set) => ({
  user: null,
  accessToken: null,
  isAuthenticated: false,
  isInitializing: true,

  setSession: async (user, accessToken, refreshToken) => {
    // Persist non-sensitive user profile + tokens to Keychain/Keystore
    await Promise.all([
      storage.setAccessToken(accessToken),
      storage.setRefreshToken(refreshToken),
      storage.setUser(user),
    ]);
    set({ user, accessToken, isAuthenticated: true });
  },

  setAccessToken: (token) => {
    storage.setAccessToken(token); // fire-and-forget; non-blocking
    set({ accessToken: token });
  },

  // logout: revoke the token server-side first, then clear local state.
  // authService.logout() always calls storage.clearAll() internally,
  // so we don't need to duplicate that here.
  logout: async () => {
    await authService.logout();
    set({ user: null, accessToken: null, isAuthenticated: false });
  },

  initializeAuth: async () => {
    try {
      const refreshToken = await storage.getRefreshToken();
      if (!refreshToken) {
        set({ isAuthenticated: false, isInitializing: false });
        return;
      }

      // Automatically calls POST /refresh. If successful, authService.refresh() 
      // already handles saving the new refresh token to SecureStore.
      const response = await authService.refresh();
      
      // Fallback: If refresh endpoint doesn't return user profile, load it from storage
      let userProfile = response.user ? {
        id:              response.user.userId,
        email:           response.user.email,
        firstName:       response.user.firstName,
        lastName:        response.user.lastName,
        role:            response.user.role as 'Customer' | 'Organizer' | 'Admin',
        isEmailVerified: response.user.isEmailVerified,
        createdAt:       new Date().toISOString(),
      } : await storage.getUser<UserProfile>();

      set({
        accessToken: response.accessToken,
        user: userProfile,
        isAuthenticated: true,
        isInitializing: false,
      });
    } catch (error) {
      console.warn('[initializeAuth] Refresh failed. Logging out...', error);
      await storage.clearAll();
      set({ accessToken: null, user: null, isAuthenticated: false, isInitializing: false });
    }
  },
}));
