'use client';
import { useMutation, useQuery } from '@tanstack/react-query';
import { apiClient } from '@/lib/api';

export type KycStatus = 'Unverified' | 'PendingKyc' | 'KycVerified' | 'KycRejected';

export interface KycStatusDto {
  status: KycStatus;
  aadhaarLastFour: string;
  hasPan: boolean;
  hasRera: boolean;
  reviewNote?: string;
  reviewedAt?: string;
}

export function useKycStatus() {
  return useQuery({
    queryKey: ['kyc', 'status'],
    queryFn: () => apiClient.get<KycStatusDto>('/verification/kyc/status').then(r => r.data),
  });
}

export function useSubmitKyc() {
  return useMutation({
    mutationFn: (formData: FormData) =>
      apiClient.post('/verification/kyc', formData, {
        headers: { 'Content-Type': 'multipart/form-data' },
      }).then(r => r.data),
  });
}
