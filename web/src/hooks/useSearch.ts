'use client';
import { useQuery } from '@tanstack/react-query';
import { apiClient } from '@/lib/api';

export interface SearchFilters {
  q?: string;
  types?: string[];
  priceMin?: number;
  priceMax?: number;
  sortBy?: string;
  cursor?: string;
  pageSize?: number;
}

export interface ListingSearchResult {
  id: string;
  title: string;
  type: string;
  priceInPaise: number;
  areaInSqMetres: number;
  originalAreaValue: number;
  originalAreaUnit: string;
  localityName: string;
  approvedAt: string;
  latitude?: number | null;
  longitude?: number | null;
}

export function useSearchListings(filters: SearchFilters, enabled = true) {
  return useQuery({
    queryKey: ['search', filters],
    queryFn: async () => {
      const params = new URLSearchParams();
      if (filters.q) params.set('q', filters.q);
      if (filters.types?.length) filters.types.forEach(t => params.append('types', t));
      if (filters.priceMin != null) params.set('priceMin', String(filters.priceMin));
      if (filters.priceMax != null) params.set('priceMax', String(filters.priceMax));
      if (filters.sortBy) params.set('sortBy', filters.sortBy);
      params.set('pageSize', String(filters.pageSize ?? 20));
      return apiClient.get(`/search/listings?${params}`).then(r => r.data);
    },
    enabled,
    staleTime: 30_000,
  });
}
