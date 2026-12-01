'use client';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { apiClient } from '@/lib/api';

export interface LeadDto {
  id: string;
  listingId: string;
  listingTitle: string;
  buyerId: string;
  status: 'New' | 'Contacted' | 'Qualified' | 'Closed' | 'Expired';
  buyerMessage?: string;
  sellerNote?: string;
  expiresAt: string;
  createdAt: string;
}

export interface CursorPage<T> {
  items: T[];
  nextCursor: string | null;
}

export function useCreateLead() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (body: { listingId: string; message?: string }) =>
      apiClient.post<LeadDto>('/leads', body).then(r => r.data),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['leads'] }),
  });
}

export function useMyLeads() {
  return useQuery({
    queryKey: ['leads', 'my'],
    queryFn: () =>
      apiClient
        .get<CursorPage<LeadDto>>('/leads/my?pageSize=20')
        .then(r => r.data),
  });
}
