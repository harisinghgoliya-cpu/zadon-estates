import { useMutation, useQuery } from '@tanstack/react-query';
import { apiClient } from './client';

// NOTE: Phone sign-in now uses Firebase Phone Auth (see app/(auth)/sign-in.tsx
// and verify-otp.tsx). The old backend request-otp/verify-otp hooks were removed;
// the Firebase ID token -> app JWT exchange is called directly from verify-otp.tsx
// against POST /identity/auth/firebase.

export interface UpdateProfileRequest {
  name: string;
  preferredLanguage: string;
  homeCityId: string;
  role: string;
  rowVersion: number;
}

export function useUpdateProfile() {
  return useMutation({
    mutationFn: (data: UpdateProfileRequest) =>
      apiClient.patch('/identity/profile', data).then(r => r.data),
  });
}

export function useGetMyProfile() {
  return useQuery({
    queryKey: ['profile'],
    queryFn: () => apiClient.get('/identity/profile').then(r => r.data),
  });
}
