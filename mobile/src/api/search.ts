import { useQuery } from '@tanstack/react-query';
import { apiClient } from './client';

export interface SearchFilters {
  q?: string;
  types?: string[];
  priceMin?: number;
  priceMax?: number;
  areaMin?: number;
  areaMax?: number;
  cityId?: string;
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
}

export interface SearchResponse {
  items: ListingSearchResult[];
  nextCursor: string | null;
  estimatedTotal: number;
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
      if (filters.areaMin != null) params.set('areaMin', String(filters.areaMin));
      if (filters.areaMax != null) params.set('areaMax', String(filters.areaMax));
      if (filters.sortBy) params.set('sortBy', filters.sortBy);
      if (filters.cursor) params.set('cursor', filters.cursor);
      params.set('pageSize', String(filters.pageSize ?? 20));
      return apiClient.get<SearchResponse>(`/search/listings?${params}`).then(r => r.data);
    },
    enabled,
    staleTime: 30_000,
  });
}
