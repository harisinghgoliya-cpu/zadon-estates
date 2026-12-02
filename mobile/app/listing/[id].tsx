import React, { useState } from 'react';
import {
  View,
  Text,
  ScrollView,
  TouchableOpacity,
  TextInput,
  Modal,
  ActivityIndicator,
  StyleSheet,
  Platform,
  KeyboardAvoidingView,
} from 'react-native';
import { useLocalSearchParams, router, Stack } from 'expo-router';
import { useTranslation } from 'react-i18next';
import { useQuery } from '@tanstack/react-query';
import { Colors, Typography, Spacing, Radius } from '../../src/constants/tokens';
import { formatPrice } from '../../src/lib/price';
import { apiClient } from '../../src/api/client';
import { useCreateLead } from '../../src/api/leads';
import { useAuthStore } from '../../src/store/authStore';

interface ListingDetail {
  id: string;
  title: string;
  description: string;
  type: string;
  priceInPaise: number;
  originalAreaValue: number;
  originalAreaUnit: string;
  localityName: string;
  photoSignedUrls: string[];
}

// GET /api/v1/listings/{id} — dedicated listing detail endpoint
function useListingById(id: string) {
  const { data, isLoading, isError } = useQuery({
    queryKey: ['listing', id],
    queryFn: () => apiClient.get<ListingDetail>(`/listings/${id}`).then(r => r.data),
    enabled: !!id,
  });
  return { listing: data ?? null, isLoading, isError };
}

const MAX_MESSAGE_LENGTH = 500;

export default function ListingDetailScreen() {
  const { id } = useLocalSearchParams<{ id: string }>();
  const { t } = useTranslation();
  const isAuthenticated = useAuthStore(s => s.isAuthenticated);

  const { listing, isLoading, isError } = useListingById(id);
  const { mutate: createLead, isPending: isSending } = useCreateLead();

  const [modalVisible, setModalVisible] = useState(false);
  const [message, setMessage] = useState('');
  const [descExpanded, setDescExpanded] = useState(false);
  const [enquirySent, setEnquirySent] = useState(false);

  const handleContactPress = () => {
    if (!isAuthenticated) {
      router.push('/(auth)/sign-in' as any);
      return;
    }
    setModalVisible(true);
  };

  const handleSendEnquiry = () => {
    if (!listing) return;
    createLead(
      { listingId: listing.id, message: message.trim() || undefined },
      {
        onSuccess: () => {
          setEnquirySent(true);
          setMessage('');
          setTimeout(() => {
            setEnquirySent(false);
            setModalVisible(false);
          }, 1800);
        },
      }
    );
  };

  if (isLoading) {
    return (
      <View style={styles.centered}>
        <ActivityIndicator color={Colors.primary} size="large" />
      </View>
    );
  }

  if (isError || !listing) {
    return (
      <View style={styles.centered}>
        <Text style={styles.errorText}>{t('errors.generic')}</Text>
        <TouchableOpacity
          style={styles.backBtn}
          onPress={() => router.back()}
          accessibilityRole="button"
          accessibilityLabel={t('auth.change_number')}
        >
          <Text style={styles.backBtnText}>← Back</Text>
        </TouchableOpacity>
      </View>
    );
  }

  return (
    <>
      <Stack.Screen
        options={{
          headerShown: true,
          headerTitle: '',
          headerBackTitle: 'Back',
          headerStyle: { backgroundColor: Colors.background },
          headerTintColor: Colors.primary,
          headerShadowVisible: false,
        }}
      />
      <ScrollView style={styles.container} contentContainerStyle={styles.content} showsVerticalScrollIndicator={false}>
        {/* Photo carousel placeholder */}
        <View style={styles.photoRow}>
          {[0, 1, 2].map(i => (
            <View key={i} style={[styles.photoSlot, i === 0 && styles.photoSlotLarge]}>
              <Text style={styles.photoIcon}>🏠</Text>
            </View>
          ))}
        </View>

        {/* Type badge + title */}
        <View style={styles.headerBlock}>
          <View style={styles.typeBadge}>
            <Text style={styles.typeBadgeText}>{listing.type}</Text>
          </View>
          <Text style={styles.title}>{listing.title}</Text>
        </View>

        {/* Price */}
        <Text style={styles.price}>{formatPrice(listing.priceInPaise)}</Text>

        {/* Quick stats row */}
        <View style={styles.statsRow}>
          <View style={styles.statItem}>
            <Text style={styles.statLabel}>Area</Text>
            <Text style={styles.statValue}>
              {listing.originalAreaValue} {listing.originalAreaUnit}
            </Text>
          </View>
          <View style={styles.statDivider} />
          <View style={styles.statItem}>
            <Text style={styles.statLabel}>Type</Text>
            <Text style={styles.statValue}>{listing.type}</Text>
          </View>
          <View style={styles.statDivider} />
          <View style={styles.statItem}>
            <Text style={styles.statLabel}>Locality</Text>
            <Text style={styles.statValue} numberOfLines={1}>{listing.localityName}</Text>
          </View>
        </View>

        {/* Description (collapsed to 3 lines) */}
        <View style={styles.section}>
          <Text style={styles.sectionTitle}>Description</Text>
          <Text
            style={styles.description}
            numberOfLines={descExpanded ? undefined : 3}
          >
            {listing.title} — {listing.localityName}
          </Text>
          <TouchableOpacity
            onPress={() => setDescExpanded(prev => !prev)}
            accessibilityRole="button"
          >
            <Text style={styles.readMore}>
              {descExpanded ? 'Show less' : 'Read more'}
            </Text>
          </TouchableOpacity>
        </View>

        <View style={styles.divider} />

        {/* Contact Seller CTA */}
        <TouchableOpacity
          style={styles.ctaButton}
          onPress={handleContactPress}
          activeOpacity={0.85}
          accessibilityRole="button"
          accessibilityLabel={t('leads.contact_seller')}
        >
          <Text style={styles.ctaButtonText}>{t('leads.contact_seller')}</Text>
        </TouchableOpacity>
      </ScrollView>

      {/* Contact modal / bottom sheet */}
      <Modal
        visible={modalVisible}
        animationType="slide"
        presentationStyle="pageSheet"
        onRequestClose={() => setModalVisible(false)}
      >
        <KeyboardAvoidingView
          style={styles.sheetContainer}
          behavior={Platform.OS === 'ios' ? 'padding' : 'height'}
        >
          {/* Handle bar */}
          <View style={styles.sheetHandle} />

          <View style={styles.sheetHeader}>
            <Text style={styles.sheetTitle}>{t('leads.contact_seller')}</Text>
            <TouchableOpacity
              onPress={() => setModalVisible(false)}
              accessibilityRole="button"
              accessibilityLabel="Close"
              style={styles.closeBtn}
            >
              <Text style={styles.closeBtnText}>✕</Text>
            </TouchableOpacity>
          </View>

          <Text style={styles.sheetSubtitle} numberOfLines={2}>
            {t('leads.listing_for', { title: listing.title })}
          </Text>

          {enquirySent ? (
            <View style={styles.successBanner}>
              <Text style={styles.successText}>✓ {t('leads.enquiry_sent')}</Text>
            </View>
          ) : (
            <>
              <Text style={styles.inputLabel}>{t('leads.your_message')}</Text>
              <TextInput
                style={styles.messageInput}
                value={message}
                onChangeText={setMessage}
                placeholder={t('leads.message_placeholder')}
                placeholderTextColor={Colors.textSecondary}
                multiline
                maxLength={MAX_MESSAGE_LENGTH}
                accessibilityLabel={t('leads.your_message')}
                textAlignVertical="top"
              />
              <Text style={styles.charCount}>
                {message.length}/{MAX_MESSAGE_LENGTH}
              </Text>

              <TouchableOpacity
                style={[styles.sendBtn, isSending && styles.sendBtnDisabled]}
                onPress={handleSendEnquiry}
                disabled={isSending}
                accessibilityRole="button"
                accessibilityLabel={t('leads.send_enquiry')}
                accessibilityState={{ busy: isSending }}
              >
                {isSending ? (
                  <ActivityIndicator color={Colors.white} size="small" />
                ) : (
                  <Text style={styles.sendBtnText}>{t('leads.send_enquiry')}</Text>
                )}
              </TouchableOpacity>
            </>
          )}
        </KeyboardAvoidingView>
      </Modal>
    </>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: Colors.background },
  content: { paddingBottom: Spacing.xxl },
  centered: {
    flex: 1,
    backgroundColor: Colors.background,
    alignItems: 'center',
    justifyContent: 'center',
    padding: Spacing.xl,
  },
  errorText: {
    fontSize: Typography.fontSize.base,
    color: Colors.textSecondary,
    textAlign: 'center',
    marginBottom: Spacing.md,
  },
  backBtn: {
    paddingHorizontal: Spacing.lg,
    paddingVertical: Spacing.sm,
    borderRadius: Radius.pill,
    borderWidth: 1.5,
    borderColor: Colors.primary,
    minHeight: 44,
    justifyContent: 'center',
  },
  backBtnText: { color: Colors.primary, fontWeight: '600', fontSize: Typography.fontSize.base },

  // Photo carousel
  photoRow: { flexDirection: 'row', height: 200, gap: 2 },
  photoSlot: {
    flex: 1,
    backgroundColor: Colors.primary + '15',
    alignItems: 'center',
    justifyContent: 'center',
  },
  photoSlotLarge: { flex: 2 },
  photoIcon: { fontSize: 36 },

  // Header
  headerBlock: { paddingHorizontal: Spacing.md, paddingTop: Spacing.md },
  typeBadge: {
    alignSelf: 'flex-start',
    backgroundColor: Colors.primary + '15',
    paddingHorizontal: Spacing.sm,
    paddingVertical: 3,
    borderRadius: Radius.pill,
    marginBottom: Spacing.xs,
  },
  typeBadgeText: { fontSize: Typography.fontSize.xs, fontWeight: '600', color: Colors.primary },
  title: {
    fontSize: Typography.fontSize.lg,
    fontWeight: '700',
    color: Colors.textPrimary,
    lineHeight: 28,
  },

  // Price
  price: {
    fontSize: Typography.fontSize.xl,
    fontWeight: '800',
    color: Colors.primary,
    paddingHorizontal: Spacing.md,
    marginTop: Spacing.xs,
  },

  // Stats
  statsRow: {
    flexDirection: 'row',
    backgroundColor: 'rgba(255,255,255,0.92)',
    marginHorizontal: Spacing.md,
    marginTop: Spacing.md,
    borderRadius: Radius.md,
    paddingVertical: Spacing.md,
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 2 },
    shadowOpacity: 0.06,
    shadowRadius: 8,
    elevation: 2,
  },
  statItem: { flex: 1, alignItems: 'center' },
  statLabel: { fontSize: Typography.fontSize.xs, color: Colors.textSecondary, marginBottom: 2 },
  statValue: { fontSize: Typography.fontSize.sm, fontWeight: '600', color: Colors.textPrimary },
  statDivider: { width: 1, backgroundColor: 'rgba(0,0,0,0.08)' },

  // Description
  section: {
    paddingHorizontal: Spacing.md,
    marginTop: Spacing.md,
  },
  sectionTitle: {
    fontSize: Typography.fontSize.base,
    fontWeight: '700',
    color: Colors.textPrimary,
    marginBottom: Spacing.xs,
  },
  description: { fontSize: Typography.fontSize.sm, color: Colors.textSecondary, lineHeight: 20 },
  readMore: { color: Colors.primary, fontSize: Typography.fontSize.sm, fontWeight: '600', marginTop: Spacing.xs },

  divider: {
    height: 1,
    backgroundColor: 'rgba(0,0,0,0.06)',
    marginHorizontal: Spacing.md,
    marginTop: Spacing.lg,
  },

  // CTA
  ctaButton: {
    marginHorizontal: Spacing.md,
    marginTop: Spacing.lg,
    backgroundColor: Colors.accent,
    borderRadius: Radius.pill,
    paddingVertical: Spacing.md,
    alignItems: 'center',
    minHeight: 52,
    justifyContent: 'center',
    shadowColor: Colors.accent,
    shadowOffset: { width: 0, height: 4 },
    shadowOpacity: 0.3,
    shadowRadius: 12,
    elevation: 4,
  },
  ctaButtonText: {
    color: Colors.white,
    fontSize: Typography.fontSize.base,
    fontWeight: '700',
    letterSpacing: 0.3,
  },

  // Bottom sheet
  sheetContainer: {
    flex: 1,
    backgroundColor: Colors.background,
    paddingHorizontal: Spacing.md,
    paddingBottom: Platform.OS === 'ios' ? Spacing.xl : Spacing.md,
  },
  sheetHandle: {
    width: 40,
    height: 4,
    backgroundColor: 'rgba(0,0,0,0.15)',
    borderRadius: 2,
    alignSelf: 'center',
    marginTop: Spacing.sm,
    marginBottom: Spacing.md,
  },
  sheetHeader: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    marginBottom: Spacing.sm,
  },
  sheetTitle: { fontSize: Typography.fontSize.lg, fontWeight: '700', color: Colors.textPrimary },
  closeBtn: { padding: Spacing.xs, minWidth: 44, minHeight: 44, alignItems: 'center', justifyContent: 'center' },
  closeBtnText: { fontSize: 18, color: Colors.textSecondary },
  sheetSubtitle: {
    fontSize: Typography.fontSize.sm,
    color: Colors.textSecondary,
    marginBottom: Spacing.md,
  },
  inputLabel: {
    fontSize: Typography.fontSize.sm,
    fontWeight: '600',
    color: Colors.textSecondary,
    marginBottom: Spacing.xs,
  },
  messageInput: {
    borderWidth: 1,
    borderColor: 'rgba(0,0,0,0.12)',
    borderRadius: Radius.md,
    padding: Spacing.md,
    fontSize: Typography.fontSize.base,
    color: Colors.textPrimary,
    minHeight: 120,
    backgroundColor: 'rgba(255,255,255,0.9)',
  },
  charCount: {
    fontSize: Typography.fontSize.xs,
    color: Colors.textSecondary,
    textAlign: 'right',
    marginTop: Spacing.xs,
    marginBottom: Spacing.md,
  },
  sendBtn: {
    backgroundColor: Colors.accent,
    borderRadius: Radius.pill,
    paddingVertical: Spacing.md,
    alignItems: 'center',
    minHeight: 52,
    justifyContent: 'center',
  },
  sendBtnDisabled: { opacity: 0.6 },
  sendBtnText: { color: Colors.white, fontSize: Typography.fontSize.base, fontWeight: '700' },

  // Success
  successBanner: {
    flex: 1,
    alignItems: 'center',
    justifyContent: 'center',
    gap: Spacing.sm,
  },
  successText: {
    fontSize: Typography.fontSize.lg,
    fontWeight: '700',
    color: Colors.success,
    textAlign: 'center',
  },
});
