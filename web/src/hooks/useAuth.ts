'use client';
import { useMutation } from '@tanstack/react-query';
import { apiClient } from '@/lib/api';

export function useRequestOtp() {
  return useMutation({
    mutationFn: (phone: string) =>
      apiClient.post('/identity/otp/request', { phone }).then(r => r.data),
  });
}

export function useVerifyOtp() {
  return useMutation({
    mutationFn: (data: { phone: string; otp: string; deviceId: string; consentVersion: string }) =>
      apiClient.post('/identity/otp/verify', data).then(r => r.data),
  });
}

export function useUpdateProfile() {
  return useMutation({
    mutationFn: (data: {
      name: string;
      preferredLanguage: string;
      homeCityId: string;
      role: string;
      rowVersion: number;
    }) => apiClient.patch('/identity/profile', data).then(r => r.data),
  });
}
