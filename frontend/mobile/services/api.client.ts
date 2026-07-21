import axios, { AxiosError, type InternalAxiosRequestConfig } from 'axios';
import { useAuthStore } from '@/store/auth.store';
import { storage } from '@/utils/storage.utils';
import Constants from 'expo-constants';

// ── Configuration ─────────────────────────────────────────────────────────────
// In production, this comes from app.json extra / EAS secrets.
let BASE_URL = process.env.EXPO_PUBLIC_API_URL ?? 'http://localhost:8080';

// Auto-detect the correct LAN IP when running in Expo Go (physical device)
if (__DEV__ && Constants.expoConfig?.hostUri) {
  // hostUri is usually something like "192.168.0.203:8081"
  const host = Constants.expoConfig.hostUri.split(':')[0];
  // Our backend is always on 8080 during local development
  BASE_URL = `http://${host}:8080`;
  console.log(`\n\n[API Client] Detected physical device or remote Expo Go.`);
  console.log(`[API Client] Auto-resolved backend API URL to: ${BASE_URL}\n\n`);
}

export const apiClient = axios.create({
  baseURL: BASE_URL,
  timeout: 15_000,
  headers: {
    'Content-Type': 'application/json',
    Accept:         'application/json',
  },
});

// ── Request Interceptor — Attach Bearer Token and Route Ports ───────────
apiClient.interceptors.request.use(
  (config: InternalAxiosRequestConfig) => {
    // Local dev microservice routing (no API gateway)
    if (__DEV__ && config.baseURL) {
      if (config.url?.startsWith('/api/v1/events')) {
        config.baseURL = config.baseURL.replace(':8080', ':8082');
      } else if (config.url?.startsWith('/api/v1/auth')) {
        config.baseURL = config.baseURL.replace(':8082', ':8080');
      }
    }

    const fullUrl = `${config.baseURL ?? ''}${config.url}`;
    console.log(`[Axios] ⬆️ Request: ${config.method?.toUpperCase()} ${fullUrl}`);
    if (config.data) {
      console.log(`[Axios] 📦 Request Body:`, JSON.stringify(config.data, null, 2));
    }

    const token = useAuthStore.getState().accessToken;
    if (token && config.headers) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error),
);

// ── Response Interceptor — 401 Token Refresh Logic ───────────────────────────
let isRefreshing = false;
let failedQueue: Array<{
  resolve: (value: unknown) => void;
  reject:  (error: unknown) => void;
}> = [];

const processQueue = (error: unknown, token: string | null = null) => {
  failedQueue.forEach((prom) => {
    if (error) prom.reject(error);
    else prom.resolve(token);
  });
  failedQueue = [];
};

apiClient.interceptors.response.use(
  (response) => {
    console.log(`[Axios] ⬇️ Response: ${response.status} from ${response.config.url}`);
    return response;
  },
  async (error: AxiosError) => {
    const originalRequest = error.config as InternalAxiosRequestConfig & { _retry?: boolean };
    const fullUrl = `${originalRequest?.baseURL ?? ''}${originalRequest?.url ?? ''}`;

    console.warn(`\n[Axios Error Details]`);
    console.warn(`URL:     ${fullUrl}`);
    console.warn(`Message: ${error.message}`);
    console.warn(`Code:    ${error.code}`);

    if (error.response) {
      console.warn(`Status:  ${error.response.status}`);
      console.warn(`Body:    `, JSON.stringify(error.response.data, null, 2));
    } else if (error.request) {
      console.warn(`The request was made but no response was received (Network Error / DNS / Timeout).`);
    } else {
      console.warn(`Error setting up request: ${error.message}`);
    }
    console.warn(`\n`);

    if (error.response?.status === 401 && !originalRequest._retry) {
      if (isRefreshing) {
        // Queue concurrent requests while refreshing
        return new Promise((resolve, reject) => {
          failedQueue.push({ resolve, reject });
        })
          .then((token) => {
            originalRequest.headers.Authorization = `Bearer ${token}`;
            return apiClient(originalRequest);
          })
          .catch((err) => Promise.reject(err));
      }

      originalRequest._retry = true;
      isRefreshing = true;

      try {
        const refreshToken = await storage.getRefreshToken();
        if (!refreshToken) throw new Error('No refresh token available');

        // Call auth service refresh endpoint
        const response = await axios.post(`${BASE_URL}/api/v1/auth/refresh`, {
          refreshToken,
        });

        const { accessToken, refreshToken: newRefreshToken } = response.data;

        useAuthStore.getState().setAccessToken(accessToken);
        if (newRefreshToken) {
          await storage.setRefreshToken(newRefreshToken);
        }

        processQueue(null, accessToken);
        originalRequest.headers.Authorization = `Bearer ${accessToken}`;
        return apiClient(originalRequest);
      } catch (refreshError) {
        processQueue(refreshError, null);
        // Force logout on refresh failure
        await useAuthStore.getState().logout();
        return Promise.reject(refreshError);
      } finally {
        isRefreshing = false;
      }
    }

    return Promise.reject(error);
  },
);

// ── API Error Helper ──────────────────────────────────────────────────────────
export interface ApiError {
  title: string;
  detail: string;
  status: number;
  errors?: Record<string, string[]>;
}

export function extractApiError(error: unknown): ApiError {
  if (axios.isAxiosError(error)) {
    const data = error.response?.data;
    return {
      title:  data?.title  ?? 'Something went wrong',
      detail: data?.detail ?? error.message,
      status: error.response?.status ?? 0,
      errors: data?.errors,
    };
  }
  return { title: 'Unexpected Error', detail: String(error), status: 0 };
}
