import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useRouter } from 'expo-router';
import { authService } from '@/services/auth.service';
import { useAuthStore } from '@/store/auth.store';
import { ME_QUERY_KEY } from './useMe';

export function useLogout() {
  const logout = useAuthStore((s) => s.logout);
  const router = useRouter();
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: () => authService.logout(),
    onSuccess: async () => {
      await logout();
      queryClient.clear(); // wipe all cached queries on logout
      router.replace('/(auth)/login');
    },
    onError: async () => {
      // Force client-side logout even if server call fails
      await logout();
      queryClient.clear();
      router.replace('/(auth)/login');
    },
  });
}
