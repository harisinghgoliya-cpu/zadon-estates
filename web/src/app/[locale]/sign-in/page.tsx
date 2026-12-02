'use client';
import { useState, useRef, useEffect } from 'react';
import { useTranslations } from 'next-intl';
import { useRouter } from 'next/navigation';
import { useLocale } from 'next-intl';
import Link from 'next/link';
import type { ConfirmationResult } from 'firebase/auth';
import { useFirebaseAuth } from '@/hooks/useAuth';

/*
 * Firebase Phone Auth sign-in (web).
 *
 * Flow: phone -> Firebase SMS/OTP -> Firebase ID token -> exchanged at
 * POST /identity/auth/firebase for our app JWT.
 *
 * DEV NOTE: The backend's Firebase:Provider=Dev means the backend does NOT
 * verify against real Firebase, but the WEB still drives the real Firebase
 * JS SDK (SMS + OTP happen in the browser). For pure-local testing WITHOUT a
 * real Firebase project you can either:
 *   - point the SDK at the Firebase Auth emulator, or
 *   - fill real NEXT_PUBLIC_FIREBASE_* values (see .env.local.example).
 *
 * All Firebase imports (RecaptchaVerifier / firebaseAuth) are loaded lazily
 * inside client-side effects/handlers so they never execute during SSR, where
 * `window` is undefined.
 */

type Step = 'phone' | 'otp';

export default function SignInPage() {
  const t = useTranslations('auth');
  const router = useRouter();
  const locale = useLocale() as 'hi' | 'en';

  const [step, setStep] = useState<Step>('phone');
  const [phone, setPhone] = useState('');
  const [otp, setOtp] = useState('');
  const [error, setError] = useState('');
  const [sending, setSending] = useState(false);

  // Holds the Firebase confirmation between step 1 and step 2.
  const confirmationRef = useRef<ConfirmationResult | null>(null);
  // Holds the invisible reCAPTCHA verifier so we can reset/clear it.
  // Typed loosely to avoid pulling firebase types into the module scope.
  const verifierRef = useRef<{ clear: () => void } | null>(null);
  const otpInputRef = useRef<HTMLInputElement>(null);

  const { mutateAsync: exchangeFirebaseToken, isPending: isExchanging } = useFirebaseAuth();

  // `phone` holds only the 10 local digits; +91 is a fixed prefix in the UI.
  const validatePhone = (tenDigits: string) => /^[6-9]\d{9}$/.test(tenDigits);

  // Clean up the reCAPTCHA verifier on unmount to avoid dangling widgets.
  useEffect(() => {
    return () => {
      verifierRef.current?.clear();
      verifierRef.current = null;
    };
  }, []);

  // Maps Firebase/transport errors to friendly i18n messages.
  const mapFirebaseError = (err: unknown): string => {
    const code =
      typeof err === 'object' && err !== null && 'code' in err
        ? String((err as { code: unknown }).code)
        : '';
    // Surface the raw Firebase code in the browser console for diagnosis.
    if (typeof window !== 'undefined') console.error('[sign-in] firebase error:', code, err);
    switch (code) {
      case 'auth/invalid-phone-number':
        return t('invalid_phone');
      case 'auth/invalid-verification-code':
        return t('invalid_otp');
      case 'auth/code-expired':
        return t('otp_expired');
      case 'auth/too-many-requests':
        return t('too_many_requests');
      default:
        // Append the code so unmapped failures are diagnosable from the UI.
        return code ? `${t('generic_error')} [${code}]` : t('generic_error');
    }
  };

  const handleSendOtp = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    if (!validatePhone(phone)) {
      setError(t('invalid_phone'));
      return;
    }
    const phoneE164 = `+91${phone}`;

    setSending(true);
    try {
      // Lazy-load Firebase only in the browser (never during SSR).
      const { RecaptchaVerifier, signInWithPhoneNumber } = await import('firebase/auth');
      const { firebaseAuth } = await import('@/lib/firebase');

      // Re-use any existing verifier; create one lazily otherwise.
      if (!verifierRef.current) {
        // Clear any stale reCAPTCHA widget left in the container (e.g. after HMR)
        // so the constructor doesn't throw "reCAPTCHA has already been rendered".
        const container = document.getElementById('recaptcha-container');
        if (container) container.innerHTML = '';
        verifierRef.current = new RecaptchaVerifier(firebaseAuth, 'recaptcha-container', {
          size: 'invisible',
        });
      }

      const confirmation = await signInWithPhoneNumber(
        firebaseAuth,
        phoneE164,
        verifierRef.current as unknown as import('firebase/auth').RecaptchaVerifier,
      );
      confirmationRef.current = confirmation;
      setStep('otp');
      setOtp('');
    } catch (err) {
      // Keep the existing reCAPTCHA verifier for reuse — clearing it here and
      // recreating on the next attempt causes "reCAPTCHA has already been rendered".
      setError(mapFirebaseError(err));
    } finally {
      setSending(false);
    }
  };

  // Focus the OTP field when we land on step 2.
  useEffect(() => {
    if (step === 'otp') otpInputRef.current?.focus();
  }, [step]);

  const handleVerifyOtp = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    if (!/^\d{6}$/.test(otp)) {
      setError(t('invalid_otp'));
      return;
    }
    if (!confirmationRef.current) {
      setError(t('generic_error'));
      setStep('phone');
      return;
    }

    try {
      // Firebase verifies the OTP and returns a user credential.
      const cred = await confirmationRef.current.confirm(otp);
      const idToken = await cred.user.getIdToken();

      // Exchange the Firebase ID token for our app session.
      const data = await exchangeFirebaseToken({
        firebaseIdToken: idToken,
        preferredLanguage: locale,
      });

      if (typeof window !== 'undefined') {
        sessionStorage.setItem('access_token', data.accessToken);
        sessionStorage.setItem('refresh_token', data.refreshToken);
        sessionStorage.setItem('user_id', data.userId);
      }

      if (data.isNewUser) router.push(`/${locale}/profile/setup`);
      else router.push(`/${locale}`);
    } catch (err) {
      setError(mapFirebaseError(err));
    }
  };

  const handleChangeNumber = () => {
    setStep('phone');
    setOtp('');
    setError('');
    confirmationRef.current = null;
    verifierRef.current?.clear();
    verifierRef.current = null;
  };

  const verifying = isExchanging;

  return (
    <div className="min-h-screen bg-ze-bg flex items-center justify-center px-4 relative overflow-hidden">
      {/* Background glow blobs */}
      <div className="absolute top-20 left-10 w-72 h-72 bg-ze-glow-saffron rounded-full blur-3xl opacity-30" />
      <div className="absolute bottom-20 right-10 w-56 h-56 bg-ze-glow-teal rounded-full blur-3xl opacity-30" />

      <div className="relative w-full max-w-sm">
        {/* Logo */}
        <div className="text-center mb-8">
          <Link href={`/${locale}`} className={`text-3xl font-bold text-primary ${locale === 'hi' ? 'font-hindi' : ''}`}>
            {locale === 'hi' ? 'ज़ादोन एस्टेट्स' : 'Zadon Estates'}
          </Link>
          <p className="text-ze-text font-semibold text-xl mt-2">{t('signin_title')}</p>
          <p className="text-ze-secondary mt-1 text-sm">
            {step === 'phone' ? t('enter_phone') : t('enter_otp')}
          </p>
        </div>

        {step === 'phone' ? (
          <form onSubmit={handleSendOtp} className="glass-card-solid p-6 space-y-4">
            <div>
              <label htmlFor="phone" className="block text-sm font-semibold text-ze-secondary mb-1">
                {t('phone_label')}
              </label>
              <div
                className={`flex items-center rounded-xl border bg-white/80 overflow-hidden focus-within:ring-2 focus-within:ring-primary/30 transition-all ${
                  error ? 'border-red-400' : 'border-gray-200 focus-within:border-primary'
                }`}
              >
                <span className="pl-4 pr-2 py-3 text-ze-text font-semibold select-none border-r border-gray-200 bg-gray-50/60">
                  +91
                </span>
                <input
                  id="phone"
                  type="tel"
                  value={phone}
                  onChange={e => { setPhone(e.target.value.replace(/\D/g, '').slice(0, 10)); setError(''); }}
                  placeholder="98XXXXXXXX"
                  className="flex-1 px-3 py-3 bg-transparent text-ze-text placeholder-ze-secondary/60 outline-none tracking-wide"
                  autoComplete="tel-national"
                  inputMode="numeric"
                  maxLength={10}
                  aria-label={t('phone_label')}
                  aria-invalid={!!error}
                  aria-describedby={error ? 'phone-error' : undefined}
                />
              </div>
              {error && (
                <p id="phone-error" className="text-red-500 text-sm mt-1" role="alert">
                  {error}
                </p>
              )}
            </div>

            <button
              type="submit"
              disabled={sending || phone.length !== 10}
              className="w-full btn-primary disabled:opacity-40 disabled:cursor-not-allowed"
              aria-busy={sending}
            >
              {sending ? (
                <span className="flex items-center justify-center gap-2">
                  <svg className="animate-spin h-4 w-4" viewBox="0 0 24 24" fill="none">
                    <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
                    <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
                  </svg>
                  {t('sending')}
                </span>
              ) : t('send_otp')}
            </button>

            <p className="text-xs text-ze-secondary text-center leading-relaxed">{t('consent')}</p>
          </form>
        ) : (
          <form onSubmit={handleVerifyOtp} className="glass-card-solid p-6 space-y-4">
            <button
              type="button"
              onClick={handleChangeNumber}
              className="text-primary text-sm hover:underline flex items-center gap-1 font-medium"
            >
              {t('change_number')}
            </button>

            <p className="text-ze-secondary text-sm">
              {t('otp_subtitle', { phone: `+91 ${phone}` })}
            </p>

            <div>
              <input
                ref={otpInputRef}
                type="text"
                inputMode="numeric"
                pattern="\d{6}"
                value={otp}
                onChange={e => {
                  setOtp(e.target.value.replace(/\D/g, '').slice(0, 6));
                  setError('');
                }}
                placeholder={t('otp_placeholder')}
                className={`w-full px-4 py-4 rounded-xl border bg-white/80 text-ze-text text-center text-2xl font-bold tracking-[1rem] placeholder-ze-secondary/60 outline-none focus:ring-2 focus:ring-primary/30 transition-all ${
                  error ? 'border-red-400' : 'border-gray-200 focus:border-primary'
                }`}
                maxLength={6}
                autoComplete="one-time-code"
                aria-label={t('otp_placeholder')}
                aria-invalid={!!error}
                aria-describedby={error ? 'otp-error' : undefined}
              />
              {error && (
                <p id="otp-error" className="text-red-500 text-sm text-center mt-1" role="alert">
                  {error}
                </p>
              )}
            </div>

            <button
              type="submit"
              disabled={verifying || otp.length < 6}
              className="w-full btn-primary disabled:opacity-40 disabled:cursor-not-allowed"
              aria-busy={verifying}
            >
              {verifying ? (
                <span className="flex items-center justify-center gap-2">
                  <svg className="animate-spin h-4 w-4" viewBox="0 0 24 24" fill="none">
                    <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
                    <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
                  </svg>
                  {t('verifying')}
                </span>
              ) : t('verify')}
            </button>
          </form>
        )}

        {/* Invisible reCAPTCHA target — required by Firebase phone auth. */}
        <div id="recaptcha-container" />
      </div>
    </div>
  );
}
