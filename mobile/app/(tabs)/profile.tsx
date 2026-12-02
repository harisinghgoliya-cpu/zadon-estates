import React from 'react';
import {
  View,
  Text,
  StyleSheet,
  ScrollView,
  TouchableOpacity,
  ActivityIndicator,
} from 'react-native';
import { useTranslation } from 'react-i18next';
import { Colors, Spacing, Typography, Radius } from '../../src/constants/tokens';
import { useMyListings, type ListingSummary } from '../../src/api/listings';
import { formatPrice } from '../../src/lib/price';

type ListingStatus = ListingSummary['status'];

const STATUS_COLORS: Record<ListingStatus, { bg: string; text: string }> = {
  Draft: { bg: 'rgba(0,0,0,0.08)', text: Colors.textSecondary },
  PendingReview: { bg: 'rgba(232,145,58,0.15)', text: '#8A4B0F' },
  Active: { bg: 'rgba(46,125,50,0.15)', text: '#2E7D32' },
  Inactive: { bg: 'rgba(211,47,47,0.12)', text: '#D32F2F' },
};

function statusI18nKey(status: ListingStatus): string {
  switch (status) {
    case 'Draft': return 'listings.status_draft';
    case 'PendingReview': return 'listings.status_pending';
    case 'Active': return 'listings.status_active';
    case 'Inactive': return 'listings.status_inactive';
  }
}

function typeI18nKey(type: ListingSummary['type']): string {
  switch (type) {
    case 'Plot': return 'listings.type_plot';
    case 'Flat': return 'listings.type_flat';
    case 'House': return 'listings.type_house';
    case 'Land': return 'listings.type_land';
  }
}

function ListingCard({ item }: { item: ListingSummary }) {
  const { t } = useTranslation();
  const statusStyle = STATUS_COLORS[item.status];

  return (
    <TouchableOpacity
      style={styles.card}
      activeOpacity={0.85}
      accessibilityRole="button"
      accessibilityLabel={`${item.title}, ${t(typeI18nKey(item.type))}, ${formatPrice(item.priceInPaise)}, ${t(statusI18nKey(item.status))}`}
    >
      <View style={styles.cardHeader}>
        <Text style={styles.cardType}>{t(typeI18nKey(item.type))}</Text>
        <View style={[styles.statusBadge, { backgroundColor: statusStyle.bg }]}>
          <Text style={[styles.statusText, { color: statusStyle.text }]}>
            {t(statusI18nKey(item.status))}
          </Text>
        </View>
      </View>
      <Text style={styles.cardTitle} numberOfLines={2}>
        {item.title}
      </Text>
      <Text style={styles.cardPrice}>{formatPrice(item.priceInPaise)}</Text>
    </TouchableOpacity>
  );
}

export default function ProfileScreen() {
  const { t } = useTranslation();
  const { data: listings, isLoading, isError, refetch } = useMyListings();

  return (
    <ScrollView
      style={styles.container}
      contentContainerStyle={styles.scrollContent}
    >
      {/* Profile header placeholder */}
      <View style={styles.profileHeader}>
        <View style={styles.avatarCircle} accessibilityRole="image" accessibilityLabel="Profile photo">
          <Text style={styles.avatarText}>👤</Text>
        </View>
        <Text style={styles.profileName}>{t('nav.profile')}</Text>
      </View>

      {/* My Listings section */}
      <View style={styles.section}>
        <Text style={styles.sectionTitle}>{t('listings.my_listings')}</Text>

        {isLoading && (
          <View style={styles.centered}>
            <ActivityIndicator
              size="large"
              color={Colors.primary}
              accessibilityLabel="Loading listings"
            />
          </View>
        )}

        {isError && (
          <View style={styles.centered}>
            <Text style={styles.errorText}>{t('errors.generic')}</Text>
            <TouchableOpacity
              style={styles.retryBtn}
              onPress={() => refetch()}
              accessibilityRole="button"
              accessibilityLabel="Retry loading listings"
            >
              <Text style={styles.retryBtnText}>Retry</Text>
            </TouchableOpacity>
          </View>
        )}

        {!isLoading && !isError && listings && listings.length === 0 && (
          <View style={styles.emptyState}>
            <Text style={styles.emptyIcon}>🏠</Text>
            <Text style={styles.emptyTitle}>{t('listings.no_listings')}</Text>
            <Text style={styles.emptySub}>{t('listings.no_listings_sub')}</Text>
          </View>
        )}

        {!isLoading && !isError && listings && listings.length > 0 && (
          <View style={styles.listingsList}>
            {listings.map(item => (
              <ListingCard key={item.id} item={item} />
            ))}
          </View>
        )}
      </View>
    </ScrollView>
  );
}

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: Colors.background,
  },
  scrollContent: {
    paddingBottom: Spacing.xxl,
  },
  profileHeader: {
    alignItems: 'center',
    paddingVertical: Spacing.xl,
    paddingHorizontal: Spacing.lg,
    gap: Spacing.sm,
  },
  avatarCircle: {
    width: 72,
    height: 72,
    borderRadius: 36,
    backgroundColor: Colors.glass,
    alignItems: 'center',
    justifyContent: 'center',
    borderWidth: 2,
    borderColor: Colors.primary,
  },
  avatarText: {
    fontSize: 32,
  },
  profileName: {
    fontSize: Typography.fontSize.lg,
    fontWeight: '700',
    color: Colors.textPrimary,
  },
  section: {
    paddingHorizontal: Spacing.lg,
    gap: Spacing.md,
  },
  sectionTitle: {
    fontSize: Typography.fontSize.lg,
    fontWeight: '700',
    color: Colors.textPrimary,
  },
  centered: {
    alignItems: 'center',
    paddingVertical: Spacing.xl,
    gap: Spacing.sm,
  },
  errorText: {
    color: Colors.error,
    fontSize: Typography.fontSize.sm,
  },
  retryBtn: {
    paddingHorizontal: Spacing.lg,
    paddingVertical: Spacing.sm,
    borderRadius: Radius.pill,
    borderWidth: 1.5,
    borderColor: Colors.primary,
    minHeight: 44,
    justifyContent: 'center',
  },
  retryBtnText: {
    color: Colors.primary,
    fontWeight: '600',
    fontSize: Typography.fontSize.sm,
  },
  emptyState: {
    alignItems: 'center',
    paddingVertical: Spacing.xl,
    gap: Spacing.sm,
  },
  emptyIcon: {
    fontSize: 48,
  },
  emptyTitle: {
    fontSize: Typography.fontSize.base,
    fontWeight: '700',
    color: Colors.textPrimary,
  },
  emptySub: {
    fontSize: Typography.fontSize.sm,
    color: Colors.textSecondary,
    textAlign: 'center',
  },
  listingsList: {
    gap: Spacing.md,
  },
  card: {
    backgroundColor: Colors.white,
    borderRadius: Radius.card,
    padding: Spacing.md,
    gap: Spacing.xs,
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 2 },
    shadowOpacity: 0.07,
    shadowRadius: 8,
    elevation: 3,
  },
  cardHeader: {
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
  },
  cardType: {
    fontSize: Typography.fontSize.xs,
    fontWeight: '600',
    color: Colors.primary,
    textTransform: 'uppercase',
    letterSpacing: 0.5,
  },
  statusBadge: {
    paddingHorizontal: Spacing.sm,
    paddingVertical: 2,
    borderRadius: Radius.pill,
  },
  statusText: {
    fontSize: Typography.fontSize.xs,
    fontWeight: '600',
  },
  cardTitle: {
    fontSize: Typography.fontSize.base,
    fontWeight: '600',
    color: Colors.textPrimary,
    lineHeight: Typography.fontSize.base * 1.4,
  },
  cardPrice: {
    fontSize: Typography.fontSize.base,
    fontWeight: '700',
    color: Colors.accent,
  },
});
