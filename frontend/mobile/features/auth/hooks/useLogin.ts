import { useMutation } from '@tanstack/react-query';
import { useRouter } from 'expo-router';
import { authService } from '@/services/auth.service';
import { useAuthStore } from '@/store/auth.store';
import type { LoginRequest } from '@/types/auth.types';
import { extractApiError } from '@/services/api.client';

export function useLogin() {
  const setSession = useAuthStore((s) => s.setSession);
  const router = useRouter();

  return useMutation({
    mutationFn: (data: LoginRequest) => authService.login(data),

    onSuccess: async (response) => {
      await setSession(
        {
          id:              response.user.userId,
          email:           response.user.email,
          firstName:       response.user.firstName,
          lastName:        response.user.lastName,
          role:            response.user.role as 'Customer' | 'Organizer' | 'Admin',
          isEmailVerified: response.user.isEmailVerified,
          createdAt:       new Date().toISOString(),
        },
        response.accessToken,
        response.refreshToken,
      );

      // Navigate to the main app home screen
      router.replace('/(app)/(explore)');
    },

    onError: (error) => {
      const apiError = extractApiError(error);
      console.warn('[useLogin] failed:', apiError.detail);
    },
  });
}
