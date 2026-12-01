import axios from 'axios';

export const apiClient = axios.create({
  baseURL: process.env.NEXT_PUBLIC_API_URL ?? 'http://localhost:5001/api/v1',
  timeout: 10000,
  headers: { 'Content-Type': 'application/json' },
});

export interface ApiError {
  code: string;
  detail: string;
  status: number;
}

export function getApiError(err: unknown): ApiError | null {
  if (axios.isAxiosError(err) && err.response?.data?.code) {
    return err.response.data as ApiError;
  }
  return null;
}
