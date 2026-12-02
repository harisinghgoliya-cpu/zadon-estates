// OTP confirm screen — Firebase Phone Auth + backend token exchange.
//
// NOTE: @react-native-firebase requires native modules, so this screen DOES NOT
// work in Expo Go. Run it from an EAS dev build (see mobile/FIREBASE_SETUP.md).
// Flow: user enters the 6-digit SMS code -> Firebase `.confirm(code)` verifies it
// -> we get a Firebase ID token -> POST it to the backend -> backend returns the
// app JWT (accessToken / refreshToken / userId).
import React, { useState, useEffect, useRef } from 'react';
import {
  View, Text, TextInput, TouchableOpacity, StyleSheet,
  KeyboardAvoidingView, Platform, ActivityIndicator,
  type TextInputInstance,
} from 'react-native';
import { router, useLocalSearchParams } from 'expo-router';
import { useTranslation } from 'react-i18next';
import { getAuth, signInWithPhoneNumber } from '@react-native-firebase/auth';
import { Colors, Typography, Spacing, Radius } from '../../src/constants/tokens';
import { apiClient } from '../../src/api/client';
import { useAuthStore } from '../../src/store/authStore';
import {
  pendingConfirmation,
  setPendingConfirmation,
  clearPendingConfirmation,
} from '../../src/lib/firebasePhone';

interface FirebaseAuthResponse {
  accessToken: string;
  refreshToken: string;
  userId: string;
  isNewUser: boolean;
  status: string;
}

// Maps a Firebase auth error code to a translated user-facing message key.
function firebaseErrorKey(code: string | undefined): string {
  switch (code) {
    case 'auth/invalid-verification-code':
      return 'errors.otp_invalid';
    case 'auth/code-expired':
    case 'auth/session-expired':
      return 'errors.otp_expired';
    case 'auth/too-many-requests':
      return 'errors.too_many_requests';
    default:
      return 'errors.generic';
  }
}

export default function VerifyOtpScreen() {
  const { phone, language } = useLocalSearchParams<{ phone: string; language?: string }>();
  const { t, i18n } = useTranslation();
  const [otp, setOtp] = useState('');
  const [error, setError] = useState('');
  const [isPending, setIsPending] = useState(false);
  const [resendSeconds, setResendSeconds] = useState(30); // IDN-R03: resend after 30s
  const setTokens = useAuthStore(s => s.setTokens);
  const inputRef = useRef<TextInputInstance>(null);

  const preferredLanguage = (language ?? i18n.language) === 'hi' ? 'hi' : 'en';

  useEffect(() => {
    inputRef.current?.focus();
    const interval = setInterval(() => {
      setResendSeconds(s => Math.max(0, s - 1));
    }, 1000);
    return () => clearInterval(interval);
  }, []);

  const handleVerify = async () => {
    setError('');
    if (!/^\d{6}$/.test(otp)) {
      setError(t('errors.invalid_otp'));
      return;
    }
    if (!pendingConfirmation) {
      // No confirmation in memory (e.g. app was reloaded). Send the user back.
      setError(t('errors.otp_expired'));
      return;
    }
    setIsPending(true);
    try {
      // 1. Firebase verifies the SMS code.
      const cred = await pendingConfirmation.confirm(otp);
      if (!cred?.user) {
        setError(t('errors.otp_invalid'));
        return;
      }
      // 2. Exchange the Firebase ID token for the app JWT at the backend.
      const idToken = await cred.user.getIdToken();
      const { data } = await apiClient.post<FirebaseAuthResponse>('/identity/auth/firebase', {
        firebaseIdToken: idToken,
        preferredLanguage,
      });
      // 3. Store app tokens and route.
      clearPendingConfirmation();
      await setTokens(data.accessToken, data.refreshToken, data.userId);
      if (data.isNewUser) {
        router.replace({ pathname: '/(auth)/select-role', params: { language: preferredLanguage } });
      } else {
        router.replace('/(tabs)');
      }
    } catch (err: unknown) {
      const fbCode = (err as { code?: string })?.code;
      if (fbCode && typeof fbCode === 'string' && fbCode.startsWith('auth/')) {
        setError(t(firebaseErrorKey(fbCode)));
      } else {
        // Backend / network error from the token exchange.
        setError(t('errors.generic'));
      }
    } finally {
      setIsPending(false);
    }
  };

  const handleResend = async () => {
    if (resendSeconds > 0) return;
    setError('');
    setResendSeconds(30);
    try {
      // Re-request the SMS and replace the stored confirmation.
      const confirmation = await signInWithPhoneNumber(getAuth(), phone ?? '');
      setPendingConfirmation(confirmation);
    } catch (err: unknown) {
      const code = (err as { code?: string })?.code;
      if (code === 'auth/too-many-requests') setError(t('errors.too_many_requests'));
      else setError(t('errors.rate_limited'));
    }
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
          onPress={() => { clearPendingConfirmation(); router.back(); }}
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
