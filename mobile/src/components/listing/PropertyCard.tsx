import React from 'react';
import { View, Text, Image, StyleSheet, TouchableOpacity } from 'react-native';
import { useTranslation } from 'react-i18next';
import { Colors, Typography, Spacing, Radius } from '../../constants/tokens';

export interface PropertyCardProps {
  id: string;
  title: string;
  price: number; // in paise
  area: number; // in sq meters
  areaUnit: 'gaj' | 'sqft' | 'sqm' | 'bigha';
  areaOriginal: number;
  type: 'Plot' | 'Flat' | 'House' | 'Land';
  locality: string;
  verificationLevel: 0 | 1 | 2 | 3 | 4;
  coverPhoto?: string;
  onPress?: () => void;
}

function formatPrice(paise: number): string {
  const rupees = paise / 100;
  if (rupees >= 10000000) return `₹${(rupees / 10000000).toFixed(1)} Cr`;
  if (rupees >= 100000) return `₹${(rupees / 100000).toFixed(0)} L`;
  return `₹${rupees.toLocaleString('en-IN')}`;
}

export function PropertyCard({
  id,
  title,
  price,
  areaOriginal,
  areaUnit,
  type,
  locality,
  verificationLevel,
  coverPhoto,
  onPress,
}: PropertyCardProps) {
  const { t } = useTranslation();
  return (
    <TouchableOpacity style={styles.card} onPress={onPress} activeOpacity={0.9}>
      <View style={styles.imageContainer}>
        {coverPhoto ? (
          <Image source={{ uri: coverPhoto }} style={styles.image} />
        ) : (
          <View style={[styles.image, styles.imagePlaceholder]} />
        )}
        {verificationLevel > 0 && (
          <View style={styles.verifiedBadge}>
            <Text style={styles.verifiedText}>✓ {t('listing.verified')}</Text>
          </View>
        )}
      </View>
      <View style={styles.info}>
        <Text style={styles.price}>{formatPrice(price)}</Text>
        <Text style={styles.area}>
          {areaOriginal} {t(`listing.${areaUnit}`)}
        </Text>
        <Text style={styles.title} numberOfLines={1}>
          {title}
        </Text>
        <Text style={styles.locality} numberOfLines={1}>
          {locality}
        </Text>
      </View>
    </TouchableOpacity>
  );
}

const styles = StyleSheet.create({
  card: {
    backgroundColor: 'rgba(255,255,255,0.92)',
    borderRadius: Radius.card,
    marginHorizontal: Spacing.md,
    marginBottom: Spacing.md,
    overflow: 'hidden',
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 4 },
    shadowOpacity: 0.1,
    shadowRadius: 16,
    elevation: 4,
  },
  imageContainer: { position: 'relative' },
  image: { width: '100%', height: 180, backgroundColor: Colors.glowSand },
  imagePlaceholder: { backgroundColor: Colors.glowSand },
  verifiedBadge: {
    position: 'absolute',
    top: Spacing.sm,
    left: Spacing.sm,
    backgroundColor: Colors.primary,
    paddingHorizontal: Spacing.sm,
    paddingVertical: 3,
    borderRadius: Radius.pill,
  },
  verifiedText: { color: Colors.white, fontSize: Typography.fontSize.xs, fontWeight: '600' },
  info: { padding: Spacing.md },
  price: { fontSize: Typography.fontSize.xl, fontWeight: '700', color: Colors.textPrimary },
  area: { fontSize: Typography.fontSize.sm, color: Colors.textSecondary, marginTop: 2 },
  title: { fontSize: Typography.fontSize.base, color: Colors.textPrimary, marginTop: Spacing.xs },
  locality: { fontSize: Typography.fontSize.sm, color: Colors.textSecondary, marginTop: 2 },
});
