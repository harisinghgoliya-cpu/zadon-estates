'use client';
import { useMutation, useQuery } from '@tanstack/react-query';
import { apiClient } from '@/lib/api';

export function useCreateListing() {
  return useMutation({
    mutationFn: (data: {
      cityId: string; localityId: string; type: string;
      title: string; description: string; priceInPaise: number;
      originalAreaValue: number; originalAreaUnit: string; addressLine?: string;
    }) => apiClient.post<{ id: string }>('/listings', data).then(r => r.data),
  });
}

export function useListing(id: string) {
  return useQuery({
    queryKey: ['listing', id],
    queryFn: () => apiClient.get(`/listings/${id}`).then(r => r.data),
    enabled: !!id,
  });
}

export function useMyListings() {
  return useQuery({
    queryKey: ['my-listings'],
    queryFn: () => apiClient.get('/listings/mine').then(r => r.data),
  });
}
