import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/services/api.client';
import type { UserProfile } from '@/types/auth.types';

interface MeResponse {
  userId: string;
  email: string;
  role: string;
  firstName: string;
  lastName: string;
  isEmailVerified: boolean;
}

export const ME_QUERY_KEY = ['auth', 'me'] as const;

export function useMe() {
  return useQuery({
    queryKey: ME_QUERY_KEY,
    queryFn: async (): Promise<UserProfile> => {
      const res = await apiClient.get<MeResponse>('/api/v1/Auth/me');
      return {
        id:              res.data.userId,
        email:           res.data.email,
        firstName:       res.data.firstName,
        lastName:        res.data.lastName,
        role:            res.data.role as 'Customer' | 'Organizer' | 'Admin',
        isEmailVerified: res.data.isEmailVerified,
        createdAt:       new Date().toISOString(),
      };
    },
    staleTime: 5 * 60 * 1000, // 5 minutes
    retry: 1,
  });
}
