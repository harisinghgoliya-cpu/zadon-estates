'use client';
import { useState, useEffect, useRef, Suspense } from 'react';
import { useTranslations } from 'next-intl';
import { useRouter, useSearchParams } from 'next/navigation';
import { useLocale } from 'next-intl';
import { useVerifyOtp, useRequestOtp } from '@/hooks/useAuth';
import { getApiError } from '@/lib/api';

function VerifyOtpForm() {
  const t = useTranslations('auth');
  const router = useRouter();
  const locale = useLocale();
  const searchParams = useSearchParams();
  const phone = searchParams.get('phone') ?? '';
  const maskedPhone = phone.replace(/(\+91)(\d{2})\d{6}(\d{2})/, '$1$2XXXXXX$3');

  const [otp, setOtp] = useState('');
  const [error, setError] = useState('');
  const [resendSeconds, setResendSeconds] = useState(30);
  const { mutate: verifyOtp, isPending } = useVerifyOtp();
  const { mutate: requestOtp } = useRequestOtp();
  const inputRef = useRef<HTMLInputElement>(null);
  // Generate a stable device ID once on mount — avoids impure call inside render/mutation.
  const deviceIdRef = useRef<string>('');

  useEffect(() => {
    if (!deviceIdRef.current) {
      // Crypto-based ID; falls back to timestamp-based on old browsers.
      deviceIdRef.current =
        typeof crypto !== 'undefined' && crypto.randomUUID
          ? 'web-' + crypto.randomUUID().replace(/-/g, '').slice(0, 12)
          : 'web-' + Date.now().toString(36);
    }
    inputRef.current?.focus();
    const interval = setInterval(() => setResendSeconds(s => Math.max(0, s - 1)), 1000);
    return () => clearInterval(interval);
  }, []);

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    if (!/^\d{6}$/.test(otp)) {
      setError('Enter a valid 6-digit OTP');
      return;
    }

    verifyOtp(
      {
        phone,
        otp,
        deviceId: deviceIdRef.current,
        consentVersion: '1.0',
      },
      {
        onSuccess: (data: { accessToken: string; isNewUser: boolean }) => {
          if (typeof window !== 'undefined') {
            sessionStorage.setItem('access_token', data.accessToken);
          }
          if (data.isNewUser) router.push(`/${locale}/profile/setup`);
          else router.push(`/${locale}`);
        },
        onError: (err) => {
          const apiErr = getApiError(err);
          const messages: Record<string, string> = {
            IDN_OTP_INVALID: 'Incorrect OTP. Please try again.',
            IDN_OTP_EXPIRED: 'OTP has expired. Request a new one.',
            IDN_OTP_LOCKED: 'Too many wrong attempts. Try again in 30 minutes.',
          };
          setError(messages[apiErr?.code ?? ''] ?? 'Something went wrong.');
        },
      }
    );
  };

  const handleResend = () => {
    setResendSeconds(30);
    requestOtp(phone, {
      onError: () => setError('Could not resend OTP. Please try again.'),
    });
  };

  return (
    <div className="min-h-screen bg-ze-bg flex items-center justify-center px-4 relative overflow-hidden">
      {/* Background glow blobs */}
      <div className="absolute top-20 right-10 w-72 h-72 bg-ze-glow-saffron rounded-full blur-3xl opacity-25" />
      <div className="absolute bottom-20 left-10 w-56 h-56 bg-ze-glow-teal rounded-full blur-3xl opacity-25" />

      <div className="relative w-full max-w-sm">
        <button
          onClick={() => router.back()}
          className="text-primary text-sm mb-6 hover:underline flex items-center gap-1 font-medium"
        >
          {t('change_number')}
        </button>

        <h1 className="text-2xl font-bold text-ze-text">{t('otp_title')}</h1>
        <p className="text-ze-secondary mt-1 mb-6 text-sm">
          {t('otp_subtitle', { phone: maskedPhone })}
        </p>

        <form onSubmit={handleSubmit} className="glass-card-solid p-6 space-y-4">
          <div>
            <input
              ref={inputRef}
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
            disabled={isPending || otp.length < 6}
            className="w-full btn-primary disabled:opacity-40 disabled:cursor-not-allowed"
            aria-busy={isPending}
          >
            {isPending ? (
              <span className="flex items-center justify-center gap-2">
                <svg className="animate-spin h-4 w-4" viewBox="0 0 24 24" fill="none">
                  <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
                  <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
                </svg>
                Verifying...
              </span>
            ) : t('verify')}
          </button>

          <button
            type="button"
            disabled={resendSeconds > 0}
            onClick={handleResend}
            className="w-full text-sm text-center text-primary disabled:text-ze-secondary disabled:cursor-not-allowed py-2 hover:underline disabled:no-underline transition-colors"
          >
            {resendSeconds > 0 ? t('resend_in', { seconds: resendSeconds }) : t('resend_otp')}
          </button>
        </form>
      </div>
    </div>
  );
}

export default function VerifyPage() {
  return (
    <Suspense>
      <VerifyOtpForm />
    </Suspense>
  );
}
