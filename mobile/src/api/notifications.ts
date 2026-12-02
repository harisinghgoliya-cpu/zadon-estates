import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { apiClient } from './client';

export interface NotificationDto {
  id: string;
  eventType: string;
  title: string;
  body: string;
  isRead: boolean;
  readAt?: string;
  createdAt: string;
}

export interface CursorPage<T> {
  items: T[];
  nextCursor: string | null;
}

export function useNotifications(cursor?: string) {
  return useQuery({
    queryKey: ['notifications', cursor],
    queryFn: () => {
      const params = cursor ? `?cursor=${cursor}&pageSize=20` : '?pageSize=20';
      return apiClient
        .get<CursorPage<NotificationDto>>(`/notifications${params}`)
        .then((r) => r.data);
    },
  });
}

export function useUnreadCount() {
  return useQuery({
    queryKey: ['notifications', 'count'],
    queryFn: () =>
      apiClient
        .get<{ count: number }>('/notifications/unread-count')
        .then((r) => r.data.count),
    staleTime: 30 * 1000, // 30s — NTF-R07: Redis cache on backend invalidates quickly
  });
}

export function useMarkRead() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: (notificationId: string) =>
      apiClient.patch(`/notifications/${notificationId}/read`).then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['notifications'] });
    },
  });
}

export function useMarkAllRead() {
  const qc = useQueryClient();
  return useMutation({
    mutationFn: () =>
      apiClient.post('/notifications/mark-all-read').then((r) => r.data),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['notifications'] });
    },
  });
}
