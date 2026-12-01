import axios from 'axios';
import { QueryClient } from '@tanstack/react-query';

export const queryClient = new QueryClient({
  defaultOptions: {
    queries: { staleTime: 5 * 60 * 1000, retry: 2 },
  },
});

export const apiClient = axios.create({
  baseURL: process.env.EXPO_PUBLIC_API_URL ?? 'https://api.zadonestates.com/api/v1',
  timeout: 10000,
  headers: { 'Content-Type': 'application/json' },
});

apiClient.interceptors.request.use((config) => {
  // Token will be injected by auth store
  return config;
});

apiClient.interceptors.response.use(
  (res) => res,
  (error) => {
    // Map API error codes to user-friendly messages
    return Promise.reject(error);
  }
);
