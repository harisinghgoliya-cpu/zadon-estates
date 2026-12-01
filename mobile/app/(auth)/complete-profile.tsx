import React, { useState } from 'react';
import {
  View, Text, TextInput, TouchableOpacity, StyleSheet, ScrollView,
} from 'react-native';
import { router } from 'expo-router';
import { useTranslation } from 'react-i18next';
import i18n from '../../src/i18n';
import { Colors, Typography, Spacing, Radius } from '../../src/constants/tokens';

export default function CompleteProfileScreen() {
  const { t } = useTranslation();
  const [name, setName] = useState('');
  const [language, setLanguage] = useState<'hi' | 'en'>('hi');
  const [nameError, setNameError] = useState('');

  const handleContinue = async () => {
    setNameError('');
    const trimmed = name.trim();
    if (trimmed.length < 2) {
      setNameError(t('errors.required'));
      return;
    }
    // Update language preference immediately
    await i18n.changeLanguage(language);
    // Profile update API call will be added in Sprint 1 Slice 2
    router.replace('/(tabs)');
  };

  return (
    <ScrollView
      style={styles.container}
      contentContainerStyle={styles.scroll}
    >
      <Text style={styles.title}>{t('auth.new_user_title')}</Text>
      <Text style={styles.subtitle}>{t('auth.new_user_subtitle')}</Text>

      <View style={styles.card}>
        {/* Name field */}
        <Text style={styles.label}>{t('auth.name_label')}</Text>
        <TextInput
          style={[styles.input, nameError ? styles.inputError : null]}
          value={name}
          onChangeText={v => { setName(v); setNameError(''); }}
          placeholder={t('auth.name_placeholder')}
          placeholderTextColor={Colors.textSecondary}
          autoCapitalize="words"
          maxLength={60}
          accessibilityLabel={t('auth.name_label')}
        />
        {nameError ? <Text style={styles.errorText}>{nameError}</Text> : null}

        {/* Language selector */}
        <Text style={[styles.label, { marginTop: Spacing.lg }]}>
          {t('auth.language_label')}
        </Text>
        <View style={styles.langRow}>
          {(['hi', 'en'] as const).map(lang => (
            <TouchableOpacity
              key={lang}
              style={[styles.langBtn, language === lang && styles.langBtnActive]}
              onPress={() => setLanguage(lang)}
              accessibilityRole="radio"
              accessibilityState={{ checked: language === lang }}
              accessibilityLabel={
                lang === 'hi' ? t('auth.language_hindi') : t('auth.language_english')
              }
            >
              <Text style={[styles.langText, language === lang && styles.langTextActive]}>
                {lang === 'hi' ? t('auth.language_hindi') : t('auth.language_english')}
              </Text>
            </TouchableOpacity>
          ))}
        </View>

        <TouchableOpacity
          style={[styles.btn, name.trim().length < 2 && styles.btnDisabled]}
          onPress={handleContinue}
          disabled={name.trim().length < 2}
          accessibilityRole="button"
          accessibilityLabel={t('auth.continue')}
        >
          <Text style={styles.btnText}>{t('auth.continue')}</Text>
        </TouchableOpacity>
      </View>
    </ScrollView>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: Colors.background },
  scroll: { padding: Spacing.lg, flexGrow: 1, justifyContent: 'center' },
  title: {
    fontSize: Typography.fontSize.xl,
    fontWeight: '700',
    color: Colors.textPrimary,
    marginBottom: Spacing.xs,
  },
  subtitle: {
    fontSize: Typography.fontSize.base,
    color: Colors.textSecondary,
    marginBottom: Spacing.xl,
  },
  card: {
    backgroundColor: 'rgba(255,255,255,0.92)',
    borderRadius: Radius.card,
    padding: Spacing.lg,
    borderWidth: 1,
    borderColor: 'rgba(255,255,255,0.4)',
  },
  label: {
    fontSize: Typography.fontSize.sm,
    fontWeight: '600',
    color: Colors.textSecondary,
    marginBottom: Spacing.xs,
  },
  input: {
    borderWidth: 1,
    borderColor: 'rgba(0,0,0,0.12)',
    borderRadius: Radius.sm,
    padding: Spacing.md,
    fontSize: Typography.fontSize.base,
    color: Colors.textPrimary,
    minHeight: 44, // A11Y-T04
  },
  inputError: { borderColor: Colors.error },
  errorText: { color: Colors.error, fontSize: Typography.fontSize.sm, marginTop: Spacing.xs },
  langRow: { flexDirection: 'row', gap: Spacing.sm, marginBottom: Spacing.sm },
  langBtn: {
    flex: 1,
    borderWidth: 1.5,
    borderColor: Colors.primary,
    borderRadius: Radius.pill,
    padding: Spacing.md,
    alignItems: 'center',
    minHeight: 44, // A11Y-T04
  },
  langBtnActive: { backgroundColor: Colors.primary },
  langText: { color: Colors.primary, fontWeight: '600', fontSize: Typography.fontSize.sm },
  langTextActive: { color: Colors.white },
  btn: {
    backgroundColor: Colors.primary,
    borderRadius: Radius.pill,
    padding: Spacing.md,
    alignItems: 'center',
    marginTop: Spacing.lg,
    minHeight: 44, // A11Y-T04
  },
  btnDisabled: { opacity: 0.4 },
  btnText: { color: Colors.white, fontSize: Typography.fontSize.base, fontWeight: '700' },
});
