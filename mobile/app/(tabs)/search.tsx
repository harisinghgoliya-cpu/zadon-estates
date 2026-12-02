import React, { useState, useCallback, useRef } from 'react';
import {
  View, Text, TextInput, TouchableOpacity, FlatList,
  StyleSheet, ActivityIndicator, Modal, ScrollView,
} from 'react-native';
import { useTranslation } from 'react-i18next';
import { router } from 'expo-router';
import { Colors, Typography, Spacing, Radius } from '../../src/constants/tokens';
import { useSearchListings, SearchFilters, ListingSearchResult } from '../../src/api/search';
import { formatPrice, rupeesToPaise } from '../../src/lib/price';

const LISTING_TYPES = ['Plot', 'Flat', 'House', 'Land'] as const;
const SORT_OPTIONS = [
  { key: 'relevance', label: 'search.sort_relevance' },
  { key: 'price_asc', label: 'search.sort_price_asc' },
  { key: 'price_desc', label: 'search.sort_price_desc' },
  { key: 'newest', label: 'search.sort_newest' },
] as const;

// PLACEHOLDER city — replace with master data API in Sprint 4
const SIKAR_CITY_ID = '00000000-0000-0000-0000-000000000001';

export default function SearchScreen() {
  const { t } = useTranslation();
  const [searchText, setSearchText] = useState('');
  const [debouncedText, setDebouncedText] = useState('');
  const [showFilters, setShowFilters] = useState(false);

  // Filters
  const [selectedTypes, setSelectedTypes] = useState<string[]>([]);
  const [priceMinInput, setPriceMinInput] = useState('');
  const [priceMaxInput, setPriceMaxInput] = useState('');
  const [sortBy, setSortBy] = useState('relevance');

  // Applied filters (only updated when user taps Apply)
  const [appliedFilters, setAppliedFilters] = useState<SearchFilters>({ cityId: SIKAR_CITY_ID, pageSize: 20 });

  const debounceTimer = useRef<ReturnType<typeof setTimeout> | undefined>(undefined);

  const handleSearchChange = useCallback((text: string) => {
    setSearchText(text);
    if (debounceTimer.current) clearTimeout(debounceTimer.current);
    debounceTimer.current = setTimeout(() => {
      setDebouncedText(text);
      setAppliedFilters(prev => ({ ...prev, q: text || undefined }));
    }, 400);
  }, []);

  const applyFilters = () => {
    const priceMin = priceMinInput ? rupeesToPaise(parseFloat(priceMinInput)) : undefined;
    const priceMax = priceMaxInput ? rupeesToPaise(parseFloat(priceMaxInput)) : undefined;
    setAppliedFilters({
      cityId: SIKAR_CITY_ID,
      q: debouncedText || undefined,
      types: selectedTypes.length > 0 ? selectedTypes : undefined,
      priceMin,
      priceMax,
      sortBy,
      pageSize: 20,
    });
    setShowFilters(false);
  };

  const clearFilters = () => {
    setSelectedTypes([]);
    setPriceMinInput('');
    setPriceMaxInput('');
    setSortBy('relevance');
    setAppliedFilters({ cityId: SIKAR_CITY_ID, q: debouncedText || undefined, pageSize: 20 });
    setShowFilters(false);
  };

  const { data, isLoading } = useSearchListings(appliedFilters, true);
  const hasActiveFilters = selectedTypes.length > 0 || !!priceMinInput || !!priceMaxInput || sortBy !== 'relevance';

  const renderItem = ({ item }: { item: ListingSearchResult }) => (
    <TouchableOpacity
      style={styles.card}
      onPress={() => router.push(`/listing/${item.id}` as any)}
      activeOpacity={0.8}
      accessibilityRole="button"
      accessibilityLabel={`${item.title}, ${formatPrice(item.priceInPaise)}`}
    >
      {/* Photo placeholder */}
      <View style={styles.photoPlaceholder}>
        <Text style={styles.photoIcon}>🏠</Text>
      </View>
      <View style={styles.cardBody}>
        <View style={styles.cardRow}>
          <View style={styles.typeBadge}>
            <Text style={styles.typeBadgeText}>{item.type}</Text>
          </View>
        </View>
        <Text style={styles.cardTitle} numberOfLines={2}>{item.title}</Text>
        <Text style={styles.cardPrice}>{formatPrice(item.priceInPaise)}</Text>
        <Text style={styles.cardArea}>
          {item.originalAreaValue} {item.originalAreaUnit} · {item.localityName}
        </Text>
      </View>
    </TouchableOpacity>
  );

  return (
    <View style={styles.container}>
      {/* Search bar */}
      <View style={styles.searchBar}>
        <TextInput
          style={styles.searchInput}
          value={searchText}
          onChangeText={handleSearchChange}
          placeholder={t('search.placeholder')}
          placeholderTextColor={Colors.textSecondary}
          returnKeyType="search"
          accessibilityLabel={t('search.placeholder')}
          accessibilityRole="searchbox"
        />
        <TouchableOpacity
          style={[styles.filterBtn, hasActiveFilters && styles.filterBtnActive]}
          onPress={() => setShowFilters(true)}
          accessibilityRole="button"
          accessibilityLabel={t('search.filters')}
        >
          <Text style={[styles.filterBtnText, hasActiveFilters && styles.filterBtnTextActive]}>
            {t('search.filters')}
            {hasActiveFilters ? ' •' : ''}
          </Text>
        </TouchableOpacity>
      </View>

      {/* Results count */}
      {data && (
        <Text style={styles.resultsCount}>
          {t('search.results', { count: data.estimatedTotal })}
        </Text>
      )}

      {/* Results list */}
      {isLoading ? (
        <View style={styles.centered}>
          <ActivityIndicator color={Colors.primary} size="large" />
          <Text style={styles.loadingText}>{t('search.searching')}</Text>
        </View>
      ) : data?.items.length === 0 ? (
        <View style={styles.centered}>
          <Text style={styles.emptyTitle}>{t('search.no_results')}</Text>
          <Text style={styles.emptyHint}>{t('search.no_results_hint')}</Text>
        </View>
      ) : (
        <FlatList
          data={data?.items ?? []}
          renderItem={renderItem}
          keyExtractor={item => item.id}
          contentContainerStyle={styles.list}
          showsVerticalScrollIndicator={false}
        />
      )}

      {/* Filter modal */}
      <Modal visible={showFilters} animationType="slide" presentationStyle="pageSheet">
        <View style={styles.filterSheet}>
          <View style={styles.filterHeader}>
            <Text style={styles.filterTitle}>{t('search.filters')}</Text>
            <TouchableOpacity onPress={() => setShowFilters(false)} accessibilityRole="button" accessibilityLabel="Close">
              <Text style={styles.closeBtn}>✕</Text>
            </TouchableOpacity>
          </View>

          <ScrollView style={styles.filterBody} contentContainerStyle={{ gap: Spacing.lg }}>
            {/* Type filter */}
            <View>
              <Text style={styles.filterLabel}>{t('search.type_filter')}</Text>
              <View style={styles.typeRow}>
                {LISTING_TYPES.map(type => (
                  <TouchableOpacity
                    key={type}
                    style={[styles.chip, selectedTypes.includes(type) && styles.chipActive]}
                    onPress={() => setSelectedTypes(prev =>
                      prev.includes(type) ? prev.filter(x => x !== type) : [...prev, type]
                    )}
                    accessibilityRole="checkbox"
                    accessibilityState={{ checked: selectedTypes.includes(type) }}
                  >
                    <Text style={[styles.chipText, selectedTypes.includes(type) && styles.chipTextActive]}>
                      {type}
                    </Text>
                  </TouchableOpacity>
                ))}
              </View>
            </View>

            {/* Price range */}
            <View>
              <Text style={styles.filterLabel}>{t('search.price_filter')}</Text>
              <View style={styles.rangeRow}>
                <TextInput
                  style={[styles.rangeInput, { flex: 1 }]}
                  value={priceMinInput}
                  onChangeText={setPriceMinInput}
                  placeholder={t('search.price_min')}
                  placeholderTextColor={Colors.textSecondary}
                  keyboardType="numeric"
                />
                <Text style={styles.rangeSep}>–</Text>
                <TextInput
                  style={[styles.rangeInput, { flex: 1 }]}
                  value={priceMaxInput}
                  onChangeText={setPriceMaxInput}
                  placeholder={t('search.price_max')}
                  placeholderTextColor={Colors.textSecondary}
                  keyboardType="numeric"
                />
              </View>
            </View>

            {/* Sort */}
            <View>
              <Text style={styles.filterLabel}>{t('search.sort_relevance')}</Text>
              <View style={{ gap: Spacing.xs }}>
                {SORT_OPTIONS.map(opt => (
                  <TouchableOpacity
                    key={opt.key}
                    style={[styles.sortOption, sortBy === opt.key && styles.sortOptionActive]}
                    onPress={() => setSortBy(opt.key)}
                    accessibilityRole="radio"
                    accessibilityState={{ checked: sortBy === opt.key }}
                  >
                    <Text style={[styles.sortOptionText, sortBy === opt.key && styles.sortOptionTextActive]}>
                      {t(opt.label as any)}
                    </Text>
                  </TouchableOpacity>
                ))}
              </View>
            </View>
          </ScrollView>

          <View style={styles.filterFooter}>
            <TouchableOpacity style={styles.clearBtn} onPress={clearFilters} accessibilityRole="button">
              <Text style={styles.clearBtnText}>{t('search.clear_filters')}</Text>
            </TouchableOpacity>
            <TouchableOpacity style={styles.applyBtn} onPress={applyFilters} accessibilityRole="button">
              <Text style={styles.applyBtnText}>{t('search.apply')}</Text>
            </TouchableOpacity>
          </View>
        </View>
      </Modal>
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: Colors.background },
  searchBar: { flexDirection: 'row', padding: Spacing.md, gap: Spacing.sm, alignItems: 'center', paddingTop: Spacing.lg },
  searchInput: { flex: 1, borderWidth: 1, borderColor: 'rgba(0,0,0,0.12)', borderRadius: Radius.pill, paddingHorizontal: Spacing.md, paddingVertical: Spacing.sm, fontSize: Typography.fontSize.base, color: Colors.textPrimary, minHeight: 44 },
  filterBtn: { paddingHorizontal: Spacing.md, paddingVertical: Spacing.sm, borderRadius: Radius.pill, borderWidth: 1.5, borderColor: Colors.primary, minHeight: 44, justifyContent: 'center' },
  filterBtnActive: { backgroundColor: Colors.primary },
  filterBtnText: { color: Colors.primary, fontWeight: '600', fontSize: Typography.fontSize.sm },
  filterBtnTextActive: { color: Colors.white },
  resultsCount: { paddingHorizontal: Spacing.lg, fontSize: Typography.fontSize.sm, color: Colors.textSecondary, marginBottom: Spacing.xs },
  centered: { flex: 1, alignItems: 'center', justifyContent: 'center', padding: Spacing.xl },
  loadingText: { color: Colors.textSecondary, marginTop: Spacing.sm },
  emptyTitle: { fontSize: Typography.fontSize.lg, fontWeight: '700', color: Colors.textPrimary, textAlign: 'center' },
  emptyHint: { fontSize: Typography.fontSize.sm, color: Colors.textSecondary, textAlign: 'center', marginTop: Spacing.xs },
  list: { padding: Spacing.md, gap: Spacing.md },
  card: { backgroundColor: 'rgba(255,255,255,0.92)', borderRadius: Radius.card, overflow: 'hidden', shadowColor: '#000', shadowOffset: { width: 0, height: 2 }, shadowOpacity: 0.08, shadowRadius: 8, elevation: 3 },
  photoPlaceholder: { height: 160, backgroundColor: Colors.primary + '15', alignItems: 'center', justifyContent: 'center' },
  photoIcon: { fontSize: 40 },
  cardBody: { padding: Spacing.md },
  cardRow: { flexDirection: 'row', marginBottom: Spacing.xs },
  typeBadge: { backgroundColor: Colors.primary + '15', paddingHorizontal: Spacing.sm, paddingVertical: 2, borderRadius: Radius.pill },
  typeBadgeText: { fontSize: Typography.fontSize.xs, fontWeight: '600', color: Colors.primary },
  cardTitle: { fontSize: Typography.fontSize.base, fontWeight: '600', color: Colors.textPrimary, marginBottom: Spacing.xs },
  cardPrice: { fontSize: Typography.fontSize.lg, fontWeight: '800', color: Colors.primary, marginBottom: 2 },
  cardArea: { fontSize: Typography.fontSize.sm, color: Colors.textSecondary },
  // Filter sheet
  filterSheet: { flex: 1, backgroundColor: Colors.background },
  filterHeader: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', padding: Spacing.lg, borderBottomWidth: 1, borderBottomColor: 'rgba(0,0,0,0.08)' },
  filterTitle: { fontSize: Typography.fontSize.lg, fontWeight: '700', color: Colors.textPrimary },
  closeBtn: { fontSize: 20, color: Colors.textSecondary, minHeight: 44, textAlignVertical: 'center' },
  filterBody: { flex: 1, padding: Spacing.lg },
  filterLabel: { fontSize: Typography.fontSize.sm, fontWeight: '600', color: Colors.textSecondary, marginBottom: Spacing.sm },
  typeRow: { flexDirection: 'row', flexWrap: 'wrap', gap: Spacing.xs },
  chip: { paddingHorizontal: Spacing.md, paddingVertical: Spacing.xs, borderRadius: Radius.pill, borderWidth: 1.5, borderColor: Colors.primary, minHeight: 36 },
  chipActive: { backgroundColor: Colors.primary },
  chipText: { color: Colors.primary, fontWeight: '600', fontSize: Typography.fontSize.sm },
  chipTextActive: { color: Colors.white },
  rangeRow: { flexDirection: 'row', alignItems: 'center', gap: Spacing.sm },
  rangeInput: { borderWidth: 1, borderColor: 'rgba(0,0,0,0.12)', borderRadius: Radius.sm, padding: Spacing.sm, fontSize: Typography.fontSize.sm, color: Colors.textPrimary, minHeight: 44 },
  rangeSep: { color: Colors.textSecondary, fontWeight: '700' },
  sortOption: { padding: Spacing.md, borderRadius: Radius.sm, borderWidth: 1, borderColor: 'rgba(0,0,0,0.08)', minHeight: 44 },
  sortOptionActive: { borderColor: Colors.primary, backgroundColor: Colors.primary + '10' },
  sortOptionText: { fontSize: Typography.fontSize.base, color: Colors.textSecondary },
  sortOptionTextActive: { color: Colors.primary, fontWeight: '600' },
  filterFooter: { flexDirection: 'row', padding: Spacing.lg, gap: Spacing.sm, borderTopWidth: 1, borderTopColor: 'rgba(0,0,0,0.08)' },
  clearBtn: { flex: 1, padding: Spacing.md, borderRadius: Radius.pill, borderWidth: 1.5, borderColor: Colors.primary, alignItems: 'center', minHeight: 44 },
  clearBtnText: { color: Colors.primary, fontWeight: '600', fontSize: Typography.fontSize.base },
  applyBtn: { flex: 2, padding: Spacing.md, borderRadius: Radius.pill, backgroundColor: Colors.primary, alignItems: 'center', minHeight: 44 },
  applyBtnText: { color: Colors.white, fontWeight: '700', fontSize: Typography.fontSize.base },
});
