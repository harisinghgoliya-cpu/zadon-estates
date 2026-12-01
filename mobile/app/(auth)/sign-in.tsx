import React, { useState } from 'react';
import {
  View, Text, TextInput, TouchableOpacity, StyleSheet,
  KeyboardAvoidingView, Platform, ScrollView, ActivityIndicator,
} from 'react-native';
import { router } from 'expo-router';
import { useTranslation } from 'react-i18next';
import { Colors, Typography, Spacing, Radius } from '../../src/constants/tokens';
import { useRequestOtp } from '../../src/api/auth';

export default function SignInScreen() {
  const { t } = useTranslation();
  const [phone, setPhone] = useState('');
  const [error, setError] = useState('');
  const { mutate: requestOtp, isPending } = useRequestOtp();

  const validatePhone = (p: string) =>
    /^\+91[6-9]\d{9}$/.test(p.replace(/\s/g, ''));

  const handleSendOtp = () => {
    setError('');
    const cleanPhone = phone.replace(/\s/g, '');
    if (!validatePhone(cleanPhone)) {
      setError(t('errors.invalid_phone'));
      return;
    }
    requestOtp(
      { phone: cleanPhone },
      {
        onSuccess: () =>
          router.push({ pathname: '/(auth)/verify-otp', params: { phone: cleanPhone } }),
        onError: (err: unknown) => {
          const code = (err as { response?: { data?: { code?: string } } })?.response?.data?.code;
          if (code === 'COMMON_RATE_LIMITED') setError(t('errors.rate_limited'));
          else setError(t('errors.generic'));
        },
      }
    );
  };

  return (
    <KeyboardAvoidingView
      style={styles.container}
      behavior={Platform.OS === 'ios' ? 'padding' : 'height'}
    >
      <ScrollView
        contentContainerStyle={styles.scroll}
        keyboardShouldPersistTaps="handled"
      >
        {/* Logo / branding */}
        <View style={styles.header}>
          <Text style={styles.appName}>ज़दोन एस्टेट्स</Text>
          <Text style={styles.title}>{t('auth.title')}</Text>
          <Text style={styles.subtitle}>{t('auth.subtitle')}</Text>
        </View>

        {/* Phone input */}
        <View style={styles.card}>
          <Text
            style={styles.label}
            accessibilityLabel={t('auth.phone_label')}
          >
            {t('auth.phone_label')}
          </Text>
          <TextInput
            style={[styles.input, error ? styles.inputError : null]}
            value={phone}
            onChangeText={setPhone}
            placeholder={t('auth.phone_placeholder')}
            placeholderTextColor={Colors.textSecondary}
            keyboardType="phone-pad"
            autoComplete="tel"
            maxLength={16}
            accessibilityLabel={t('auth.phone_label')}
            accessibilityHint="Enter your Indian mobile number with country code +91"
          />
          {error ? <Text style={styles.errorText}>{error}</Text> : null}

          <TouchableOpacity
            style={[styles.btn, isPending && styles.btnDisabled]}
            onPress={handleSendOtp}
            disabled={isPending}
            activeOpacity={0.8}
            accessibilityRole="button"
            accessibilityLabel={t('auth.send_otp')}
          >
            {isPending
              ? <ActivityIndicator color={Colors.white} />
              : <Text style={styles.btnText}>{t('auth.send_otp')}</Text>
            }
          </TouchableOpacity>

          <Text style={styles.consent}>{t('auth.consent_text')}</Text>
        </View>
      </ScrollView>
    </KeyboardAvoidingView>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: Colors.background },
  scroll: { flexGrow: 1, padding: Spacing.lg, justifyContent: 'center' },
  header: { alignItems: 'center', marginBottom: Spacing.xl },
  appName: {
    fontSize: 28,
    fontWeight: '800',
    color: Colors.primary,
    marginBottom: Spacing.sm,
  },
  title: {
    fontSize: Typography.fontSize.xl,
    fontWeight: '700',
    color: Colors.textPrimary,
    textAlign: 'center',
  },
  subtitle: {
    fontSize: Typography.fontSize.base,
    color: Colors.textSecondary,
    textAlign: 'center',
    marginTop: Spacing.xs,
  },
  card: {
    backgroundColor: 'rgba(255,255,255,0.92)',
    borderRadius: Radius.card,
    padding: Spacing.lg,
    borderWidth: 1,
    borderColor: 'rgba(255,255,255,0.4)',
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 4 },
    shadowOpacity: 0.1,
    shadowRadius: 16,
    elevation: 4,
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
  btn: {
    backgroundColor: Colors.primary,
    borderRadius: Radius.pill,
    padding: Spacing.md,
    alignItems: 'center',
    marginTop: Spacing.lg,
    minHeight: 44, // A11Y-T04
  },
  btnDisabled: { opacity: 0.6 },
  btnText: { color: Colors.white, fontSize: Typography.fontSize.base, fontWeight: '700' },
  consent: {
    fontSize: Typography.fontSize.xs,
    color: Colors.textSecondary,
    textAlign: 'center',
    marginTop: Spacing.md,
  },
});
