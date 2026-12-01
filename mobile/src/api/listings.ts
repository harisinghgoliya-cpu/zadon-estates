import { useMutation, useQuery } from '@tanstack/react-query';
import { apiClient } from './client';

export interface CreateListingRequest {
  cityId: string;
  localityId: string;
  type: 'Plot' | 'Flat' | 'House' | 'Land';
  title: string;
  description: string;
  priceInPaise: number;
  originalAreaValue: number;
  originalAreaUnit: 'SqMetres' | 'SqFt' | 'Gaj' | 'Bigha' | 'Biswa' | 'Acre';
  addressLine?: string;
}

export interface ListingSummary {
  id: string;
  title: string;
  type: 'Plot' | 'Flat' | 'House' | 'Land';
  priceInPaise: number;
  status: 'Draft' | 'PendingReview' | 'Active' | 'Inactive';
}

export function useCreateListing() {
  return useMutation({
    mutationFn: (data: CreateListingRequest) =>
      apiClient.post<{ id: string }>('/listings', data).then(r => r.data),
  });
}

export function useSubmitForReview() {
  return useMutation({
    mutationFn: (listingId: string) =>
      apiClient.post(`/listings/${listingId}/submit`).then(r => r.data),
  });
}

export function useMyListings() {
  return useQuery<ListingSummary[]>({
    queryKey: ['my-listings'],
    queryFn: () => apiClient.get<ListingSummary[]>('/listings/mine').then(r => r.data),
  });
}

export function useListing(id: string) {
  return useQuery({
    queryKey: ['listing', id],
    queryFn: () => apiClient.get(`/listings/${id}`).then(r => r.data),
    enabled: !!id,
  });
}
