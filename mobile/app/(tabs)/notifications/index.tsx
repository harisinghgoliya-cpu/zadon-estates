import React from 'react';
import {
  View,
  Text,
  FlatList,
  TouchableOpacity,
  ActivityIndicator,
  StyleSheet,
} from 'react-native';
import { useTranslation } from 'react-i18next';
import { Colors, Typography, Spacing, Radius } from '../../../src/constants/tokens';
import {
  NotificationDto,
  useNotifications,
  useMarkRead,
  useMarkAllRead,
} from '../../../src/api/notifications';

function timeAgo(dateStr: string): string {
  const diff = Date.now() - new Date(dateStr).getTime();
  const mins = Math.floor(diff / 60000);
  if (mins < 1) {
    return 'just now';
  }

  if (mins < 60) {
    return `${mins} minute${mins === 1 ? '' : 's'} ago`;
  }

  const hours = Math.floor(mins / 60);
  if (hours < 24) {
    return `${hours} hour${hours === 1 ? '' : 's'} ago`;
  }

  const days = Math.floor(hours / 24);
  return `${days} day${days === 1 ? '' : 's'} ago`;
}

function NotificationItem({
  item,
  onMarkRead,
}: {
  item: NotificationDto;
  onMarkRead: (id: string) => void;
}) {
  return (
    <TouchableOpacity
      style={[styles.card, item.isRead ? styles.cardRead : styles.cardUnread]}
      onPress={() => !item.isRead && onMarkRead(item.id)}
      accessibilityRole="button"
      accessibilityLabel={item.title}
      activeOpacity={0.8}
    >
      {!item.isRead && <View style={styles.accentBar} accessibilityElementsHidden />}
      <View style={styles.cardContent}>
        <Text
          style={[styles.cardTitle, item.isRead ? styles.cardTitleRead : styles.cardTitleUnread]}
          numberOfLines={2}
        >
          {item.title}
        </Text>
        <Text style={styles.cardBody} numberOfLines={3}>
          {item.body}
        </Text>
        <Text style={styles.cardTime}>{timeAgo(item.createdAt)}</Text>
      </View>
    </TouchableOpacity>
  );
}

function NotificationSkeleton() {
  return (
    <View style={[styles.card, styles.skeletonCard]}>
      <View style={[styles.skeletonLine, { width: '60%' }]} />
      <View style={[styles.skeletonLine, { width: '90%', marginTop: Spacing.xs }]} />
      <View style={[styles.skeletonLine, { width: '40%', marginTop: Spacing.xs }]} />
    </View>
  );
}

export default function NotificationsScreen() {
  const { t } = useTranslation();
  const { data, isLoading } = useNotifications();
  const markRead = useMarkRead();
  const markAllRead = useMarkAllRead();

  const notifications = data?.items ?? [];
  const hasUnread = notifications.some((n) => !n.isRead);

  return (
    <View style={styles.container}>
      {/* Header */}
      <View style={styles.header}>
        <Text style={styles.headerTitle}>{t('notifications.title')}</Text>
        {hasUnread && (
          <TouchableOpacity
            style={styles.markAllBtn}
            onPress={() => markAllRead.mutate()}
            accessibilityRole="button"
            accessibilityLabel={t('notifications.mark_all_read')}
          >
            <Text style={styles.markAllText}>{t('notifications.mark_all_read')}</Text>
          </TouchableOpacity>
        )}
      </View>

      {isLoading ? (
        <View style={styles.list}>
          <NotificationSkeleton />
          <NotificationSkeleton />
          <NotificationSkeleton />
        </View>
      ) : notifications.length === 0 ? (
        <View style={styles.empty}>
          <Text style={styles.emptyIcon}>🔔</Text>
          <Text style={styles.emptyTitle}>{t('notifications.no_notifications')}</Text>
          <Text style={styles.emptyHint}>{t('notifications.no_notifications_hint')}</Text>
        </View>
      ) : (
        <FlatList
          data={notifications}
          keyExtractor={(item) => item.id}
          renderItem={({ item }) => (
            <NotificationItem
              item={item}
              onMarkRead={(id) => markRead.mutate(id)}
            />
          )}
          contentContainerStyle={styles.list}
          showsVerticalScrollIndicator={false}
        />
      )}
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: Colors.background },

  header: {
    paddingHorizontal: Spacing.md,
    paddingTop: Spacing.lg + Spacing.sm,
    paddingBottom: Spacing.sm,
    borderBottomWidth: 1,
    borderBottomColor: 'rgba(0,0,0,0.06)',
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
  },
  headerTitle: {
    fontSize: Typography.fontSize.xl,
    fontWeight: '800',
    color: Colors.textPrimary,
  },
  markAllBtn: {
    paddingVertical: Spacing.xs,
    paddingHorizontal: Spacing.sm,
  },
  markAllText: {
    fontSize: Typography.fontSize.sm,
    color: Colors.primary,
    fontWeight: '600',
  },

  list: { padding: Spacing.md, gap: Spacing.sm },

  // Card
  card: {
    backgroundColor: 'rgba(255,255,255,0.92)',
    borderRadius: Radius.card,
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 2 },
    shadowOpacity: 0.06,
    shadowRadius: 8,
    elevation: 2,
    overflow: 'hidden',
    flexDirection: 'row',
  },
  cardUnread: {
    backgroundColor: '#FFFFFF',
  },
  cardRead: {
    backgroundColor: 'rgba(255,255,255,0.65)',
    opacity: 0.8,
  },
  accentBar: {
    width: 4,
    backgroundColor: Colors.accent,
    borderTopLeftRadius: Radius.card,
    borderBottomLeftRadius: Radius.card,
  },
  cardContent: {
    flex: 1,
    padding: Spacing.md,
  },
  cardTitle: {
    fontSize: Typography.fontSize.base,
    color: Colors.textPrimary,
    lineHeight: 20,
  },
  cardTitleUnread: {
    fontWeight: '700',
  },
  cardTitleRead: {
    fontWeight: '400',
  },
  cardBody: {
    fontSize: Typography.fontSize.sm,
    color: Colors.textSecondary,
    marginTop: 4,
    lineHeight: 20,
  },
  cardTime: {
    fontSize: Typography.fontSize.xs,
    color: Colors.textSecondary,
    marginTop: Spacing.xs,
  },

  // Skeleton
  skeletonCard: { opacity: 0.6, padding: Spacing.md },
  skeletonLine: {
    height: 14,
    backgroundColor: Colors.glowSand,
    borderRadius: 7,
  },

  // Empty state
  empty: {
    flex: 1,
    alignItems: 'center',
    justifyContent: 'center',
    padding: Spacing.xl,
    gap: Spacing.sm,
  },
  emptyIcon: { fontSize: 48, marginBottom: Spacing.xs },
  emptyTitle: {
    fontSize: Typography.fontSize.lg,
    fontWeight: '700',
    color: Colors.textPrimary,
    textAlign: 'center',
  },
  emptyHint: {
    fontSize: Typography.fontSize.sm,
    color: Colors.textSecondary,
    textAlign: 'center',
    lineHeight: 20,
  },
});
