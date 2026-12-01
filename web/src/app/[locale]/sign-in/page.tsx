'use client';
import { useState } from 'react';
import { useTranslations } from 'next-intl';
import { useRouter } from 'next/navigation';
import { useLocale } from 'next-intl';
import Link from 'next/link';
import { useRequestOtp } from '@/hooks/useAuth';
import { getApiError } from '@/lib/api';

export default function SignInPage() {
  const t = useTranslations('auth');
  const router = useRouter();
  const locale = useLocale();
  const [phone, setPhone] = useState('');
  const [error, setError] = useState('');
  const { mutate: requestOtp, isPending } = useRequestOtp();

  const validatePhone = (p: string) => /^\+91[6-9]\d{9}$/.test(p.replace(/\s/g, ''));

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    const cleanPhone = phone.replace(/\s/g, '');
    if (!validatePhone(cleanPhone)) {
      setError('Enter a valid Indian mobile number (+91 followed by 10 digits starting with 6–9)');
      return;
    }
    requestOtp(cleanPhone, {
      onSuccess: () => {
        router.push(`/${locale}/sign-in/verify?phone=${encodeURIComponent(cleanPhone)}`);
      },
      onError: (err) => {
        const apiErr = getApiError(err);
        if (apiErr?.code === 'COMMON_RATE_LIMITED')
          setError('Too many OTP requests. Please wait 15 minutes.');
        else setError('Something went wrong. Please try again.');
      },
    });
  };

  return (
    <div className="min-h-screen bg-ze-bg flex items-center justify-center px-4 relative overflow-hidden">
      {/* Background glow blobs */}
      <div className="absolute top-20 left-10 w-72 h-72 bg-ze-glow-saffron rounded-full blur-3xl opacity-30" />
      <div className="absolute bottom-20 right-10 w-56 h-56 bg-ze-glow-teal rounded-full blur-3xl opacity-30" />

      <div className="relative w-full max-w-sm">
        {/* Logo */}
        <div className="text-center mb-8">
          <Link href={`/${locale}`} className="text-3xl font-bold text-primary font-hindi">
            ज़ादोन एस्टेट्स
          </Link>
          <p className="text-ze-text font-semibold text-xl mt-2">{t('signin_title')}</p>
          <p className="text-ze-secondary mt-1 text-sm">{t('signin_subtitle')}</p>
        </div>

        <form onSubmit={handleSubmit} className="glass-card-solid p-6 space-y-4">
          <div>
            <label htmlFor="phone" className="block text-sm font-semibold text-ze-secondary mb-1">
              {t('phone_label')}
            </label>
            <input
              id="phone"
              type="tel"
              value={phone}
              onChange={e => { setPhone(e.target.value); setError(''); }}
              placeholder={t('phone_placeholder')}
              className={`w-full px-4 py-3 rounded-xl border bg-white/80 text-ze-text placeholder-ze-secondary/60 outline-none focus:ring-2 focus:ring-primary/30 transition-all ${
                error ? 'border-red-400' : 'border-gray-200 focus:border-primary'
              }`}
              autoComplete="tel"
              inputMode="tel"
              maxLength={16}
              aria-label={t('phone_label')}
              aria-invalid={!!error}
              aria-describedby={error ? 'phone-error' : undefined}
            />
            {error && (
              <p id="phone-error" className="text-red-500 text-sm mt-1" role="alert">
                {error}
              </p>
            )}
          </div>

          <button
            type="submit"
            disabled={isPending || !phone}
            className="w-full btn-primary disabled:opacity-40 disabled:cursor-not-allowed"
            aria-busy={isPending}
          >
            {isPending ? (
              <span className="flex items-center justify-center gap-2">
                <svg className="animate-spin h-4 w-4" viewBox="0 0 24 24" fill="none">
                  <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
                  <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
                </svg>
                Sending...
              </span>
            ) : t('send_otp')}
          </button>

          <p className="text-xs text-ze-secondary text-center leading-relaxed">{t('consent')}</p>
        </form>
      </div>
    </div>
  );
}
