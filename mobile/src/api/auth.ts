import { useMutation } from '@tanstack/react-query';
import { apiClient } from './client';

interface RequestOtpRequest { phone: string; }
interface VerifyOtpRequest { phone: string; otp: string; deviceId: string; consentVersion: string; }

export interface VerifyOtpResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  isNewUser: boolean;
  userId: string;
}

export function useRequestOtp() {
  return useMutation({
    mutationFn: (data: RequestOtpRequest) =>
      apiClient.post('/identity/otp/request', data).then(r => r.data),
  });
}

export function useVerifyOtp() {
  return useMutation({
    mutationFn: (data: VerifyOtpRequest) =>
      apiClient.post<VerifyOtpResponse>('/identity/otp/verify', data).then(r => r.data),
  });
}
