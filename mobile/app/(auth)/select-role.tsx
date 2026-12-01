import React, { useState } from 'react';
import {
  View, Text, TouchableOpacity, StyleSheet, ScrollView,
} from 'react-native';
import { router, useLocalSearchParams } from 'expo-router';
import { useTranslation } from 'react-i18next';
import { Colors, Typography, Spacing, Radius } from '../../src/constants/tokens';
import { useUpdateProfile } from '../../src/api/auth';

const ROLES = [
  { key: 'Buyer', labelKey: 'auth.role_buyer', descKey: 'auth.role_buyer_desc', icon: '🏠' },
  { key: 'Owner', labelKey: 'auth.role_owner', descKey: 'auth.role_owner_desc', icon: '🔑' },
  { key: 'Agent', labelKey: 'auth.role_agent', descKey: 'auth.role_agent_desc', icon: '👔' },
  { key: 'Builder', labelKey: 'auth.role_builder', descKey: 'auth.role_builder_desc', icon: '🏗️' },
] as const;

type Role = typeof ROLES[number]['key'];

export default function SelectRoleScreen() {
  const { t } = useTranslation();
  const params = useLocalSearchParams<{ name: string; language: string }>();
  const [selected, setSelected] = useState<Role | null>(null);
  const [error, setError] = useState('');
  const { mutate: updateProfile, isPending } = useUpdateProfile();

  const handleContinue = () => {
    if (!selected) { setError('Please select your role'); return; }
    setError('');

    updateProfile(
      {
        name: params.name ?? '',
        preferredLanguage: params.language ?? 'hi',
        homeCityId: 'SIKAR_CITY_ID', // TODO [ZE-001]: replace with actual city UUID from master data API
        role: selected,
        rowVersion: 0,
      },
      {
        onSuccess: () => router.replace('/(tabs)'),
        onError: () => setError('Could not save profile. Please try again.'),
      }
    );
  };

  return (
    <ScrollView style={styles.container} contentContainerStyle={styles.scroll}>
      <Text style={styles.title}>{t('auth.role_title')}</Text>
      <Text style={styles.subtitle}>{t('auth.role_subtitle')}</Text>

      <View style={styles.grid}>
        {ROLES.map(role => (
          <TouchableOpacity
            key={role.key}
            style={[styles.card, selected === role.key && styles.cardSelected]}
            onPress={() => { setSelected(role.key); setError(''); }}
            activeOpacity={0.8}
            accessibilityRole="radio"
            accessibilityState={{ checked: selected === role.key }}
            accessibilityLabel={t(role.labelKey)}
          >
            <Text style={styles.icon}>{role.icon}</Text>
            <Text style={[styles.cardTitle, selected === role.key && styles.cardTitleSelected]}>
              {t(role.labelKey)}
            </Text>
            <Text style={[styles.cardDesc, selected === role.key && styles.cardDescSelected]}>
              {t(role.descKey)}
            </Text>
          </TouchableOpacity>
        ))}
      </View>

      {error ? <Text style={styles.errorText}>{error}</Text> : null}

      <TouchableOpacity
        style={[styles.btn, (!selected || isPending) && styles.btnDisabled]}
        onPress={handleContinue}
        disabled={!selected || isPending}
        accessibilityRole="button"
        accessibilityLabel={isPending ? t('auth.saving') : t('auth.continue')}
      >
        <Text style={styles.btnText}>
          {isPending ? t('auth.saving') : t('auth.continue')}
        </Text>
      </TouchableOpacity>
    </ScrollView>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: Colors.background },
  scroll: { padding: Spacing.lg, flexGrow: 1 },
  title: { fontSize: Typography.fontSize.xl, fontWeight: '700', color: Colors.textPrimary, marginBottom: Spacing.xs },
  subtitle: { fontSize: Typography.fontSize.base, color: Colors.textSecondary, marginBottom: Spacing.xl },
  grid: { flexDirection: 'row', flexWrap: 'wrap', gap: Spacing.sm, marginBottom: Spacing.xl },
  card: {
    width: '48%',
    backgroundColor: 'rgba(255,255,255,0.9)',
    borderRadius: Radius.card,
    padding: Spacing.md,
    borderWidth: 2,
    borderColor: 'transparent',
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 2 },
    shadowOpacity: 0.06,
    shadowRadius: 8,
    elevation: 2,
    minHeight: 44, // A11Y-T04
  },
  cardSelected: { borderColor: Colors.primary, backgroundColor: 'rgba(15,95,90,0.08)' },
  icon: { fontSize: 28, marginBottom: Spacing.xs },
  cardTitle: { fontSize: Typography.fontSize.base, fontWeight: '700', color: Colors.textPrimary },
  cardTitleSelected: { color: Colors.primary },
  cardDesc: { fontSize: Typography.fontSize.sm, color: Colors.textSecondary, marginTop: 2 },
  cardDescSelected: { color: Colors.primary },
  errorText: { color: Colors.error, fontSize: Typography.fontSize.sm, textAlign: 'center', marginBottom: Spacing.md },
  btn: {
    backgroundColor: Colors.primary,
    borderRadius: Radius.pill,
    padding: Spacing.md,
    alignItems: 'center',
    minHeight: 44, // A11Y-T04
  },
  btnDisabled: { opacity: 0.4 },
  btnText: { color: Colors.white, fontSize: Typography.fontSize.base, fontWeight: '700' },
});
