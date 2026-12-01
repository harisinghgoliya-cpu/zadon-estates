import React, { useState, useEffect, useRef } from 'react';
import {
  View, Text, TextInput, TouchableOpacity, StyleSheet,
  KeyboardAvoidingView, Platform, ActivityIndicator,
  type TextInputInstance,
} from 'react-native';
import { router, useLocalSearchParams } from 'expo-router';
import { useTranslation } from 'react-i18next';
import * as Device from 'expo-device';
import { Colors, Typography, Spacing, Radius } from '../../src/constants/tokens';
import { useVerifyOtp, useRequestOtp } from '../../src/api/auth';
import { useAuthStore } from '../../src/store/authStore';

export default function VerifyOtpScreen() {
  const { phone } = useLocalSearchParams<{ phone: string }>();
  const { t } = useTranslation();
  const [otp, setOtp] = useState('');
  const [error, setError] = useState('');
  const [resendSeconds, setResendSeconds] = useState(30); // IDN-R03: resend after 30s
  const { mutate: verifyOtp, isPending } = useVerifyOtp();
  const { mutate: requestOtp } = useRequestOtp();
  const setTokens = useAuthStore(s => s.setTokens);
  const inputRef = useRef<TextInputInstance>(null);

  useEffect(() => {
    inputRef.current?.focus();
    const interval = setInterval(() => {
      setResendSeconds(s => Math.max(0, s - 1));
    }, 1000);
    return () => clearInterval(interval);
  }, []);

  const handleVerify = () => {
    setError('');
    if (!/^\d{6}$/.test(otp)) {
      setError(t('errors.invalid_otp'));
      return;
    }
    verifyOtp(
      {
        phone: phone ?? '',
        otp,
        deviceId: Device.modelId ?? 'unknown',
        consentVersion: '1.0',
      },
      {
        onSuccess: async (data) => {
          await setTokens(data.accessToken, data.refreshToken, data.userId);
          if (data.isNewUser) {
            router.replace('/(auth)/complete-profile');
          } else {
            router.replace('/(tabs)');
          }
        },
        onError: (err: unknown) => {
          const code = (err as { response?: { data?: { code?: string } } })?.response?.data?.code;
          const messages: Record<string, string> = {
            IDN_OTP_INVALID: t('errors.otp_invalid'),
            IDN_OTP_EXPIRED: t('errors.otp_expired'),
            IDN_OTP_LOCKED: t('errors.otp_locked'),
          };
          setError(messages[code ?? ''] ?? t('errors.generic'));
        },
      }
    );
  };

  const handleResend = () => {
    if (resendSeconds > 0) return;
    setResendSeconds(30);
    requestOtp(
      { phone: phone ?? '' },
      {
        onError: () => setError(t('errors.rate_limited')),
      }
    );
  };

  const maskedPhone = phone?.replace(/(\+91)(\d{2})\d{6}(\d{2})/, '$1$2XXXXXX$3');

  return (
    <KeyboardAvoidingView
      style={styles.container}
      behavior={Platform.OS === 'ios' ? 'padding' : 'height'}
    >
      <View style={styles.inner}>
        <TouchableOpacity
          style={styles.back}
          onPress={() => router.back()}
          accessibilityRole="button"
          accessibilityLabel="Go back"
        >
          <Text style={styles.backText}>← {t('auth.change_number')}</Text>
        </TouchableOpacity>

        <Text style={styles.title}>{t('auth.otp_sent_title')}</Text>
        <Text style={styles.subtitle}>
          {t('auth.otp_sent_subtitle', { phone: maskedPhone })}
        </Text>

        <View style={styles.card}>
          <TextInput
            ref={inputRef}
            style={[styles.otpInput, error ? styles.inputError : null]}
            value={otp}
            onChangeText={v => {
              setOtp(v.replace(/\D/g, '').slice(0, 6));
              setError('');
            }}
            placeholder={t('auth.otp_placeholder')}
            placeholderTextColor={Colors.textSecondary}
            keyboardType="number-pad"
            maxLength={6}
            accessibilityLabel={t('auth.otp_placeholder')}
            autoComplete="one-time-code"
          />
          {error ? (
            <Text style={styles.errorText}>{error}</Text>
          ) : null}

          <TouchableOpacity
            style={[styles.btn, (isPending || otp.length < 6) && styles.btnDisabled]}
            onPress={handleVerify}
            disabled={isPending || otp.length < 6}
            activeOpacity={0.8}
            accessibilityRole="button"
            accessibilityLabel={t('auth.verify')}
          >
            {isPending
              ? <ActivityIndicator color={Colors.white} />
              : <Text style={styles.btnText}>{t('auth.verify')}</Text>
            }
          </TouchableOpacity>

          <TouchableOpacity
            style={[styles.resendBtn, resendSeconds > 0 && styles.resendDisabled]}
            onPress={handleResend}
            disabled={resendSeconds > 0}
            accessibilityRole="button"
          >
            <Text style={[styles.resendText, resendSeconds > 0 && { color: Colors.textSecondary }]}>
              {resendSeconds > 0
                ? t('auth.resend_in', { seconds: resendSeconds })
                : t('auth.resend_otp')
              }
            </Text>
          </TouchableOpacity>
        </View>
      </View>
    </KeyboardAvoidingView>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: Colors.background },
  inner: { flex: 1, padding: Spacing.lg, justifyContent: 'center' },
  back: { marginBottom: Spacing.lg, minHeight: 44, justifyContent: 'center' },
  backText: { color: Colors.primary, fontSize: Typography.fontSize.base },
  title: {
    fontSize: Typography.fontSize.xl,
    fontWeight: '700',
    color: Colors.textPrimary,
  },
  subtitle: {
    fontSize: Typography.fontSize.base,
    color: Colors.textSecondary,
    marginTop: Spacing.xs,
    marginBottom: Spacing.xl,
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
  otpInput: {
    borderWidth: 2,
    borderColor: Colors.primary,
    borderRadius: Radius.sm,
    padding: Spacing.md,
    fontSize: 24,
    fontWeight: '700',
    color: Colors.textPrimary,
    textAlign: 'center',
    letterSpacing: 8,
    minHeight: 56,
  },
  inputError: { borderColor: Colors.error },
  errorText: {
    color: Colors.error,
    fontSize: Typography.fontSize.sm,
    marginTop: Spacing.xs,
    textAlign: 'center',
  },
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
  resendBtn: {
    alignItems: 'center',
    marginTop: Spacing.md,
    minHeight: 44, // A11Y-T04
    justifyContent: 'center',
  },
  resendDisabled: { opacity: 0.6 },
  resendText: { color: Colors.primary, fontSize: Typography.fontSize.sm, fontWeight: '500' },
});
