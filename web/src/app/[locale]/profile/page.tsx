'use client';
import Link from 'next/link';
import { useLocale, useTranslations } from 'next-intl';
import { useKycStatus, type KycStatus } from '@/hooks/useVerification';

const KYC_BADGE: Record<KycStatus, { label: string; className: string }> = {
  Unverified: { label: 'status_unverified', className: 'bg-gray-100 text-gray-500' },
  PendingKyc: { label: 'status_pending', className: 'bg-blue-50 text-blue-600' },
  KycVerified: { label: 'status_verified', className: 'bg-green-50 text-green-700' },
  KycRejected: { label: 'status_rejected', className: 'bg-red-50 text-red-600' },
};

export default function ProfilePage() {
  const t = useTranslations('verification');
  const locale = useLocale();
  const { data: kycStatus } = useKycStatus();

  const status = kycStatus?.status ?? 'Unverified';
  const badge = KYC_BADGE[status];

  return (
    <div className="min-h-screen bg-ze-bg py-10 px-4">
      <div className="max-w-2xl mx-auto space-y-6">
        <h1 className="text-3xl font-bold text-ze-text">Account</h1>

        {/* KYC / Identity Verification row */}
        <Link
          href={`/${locale}/verify`}
          className="flex items-center justify-between glass-card-solid px-5 py-4 hover:shadow-md transition-shadow"
          aria-label={t('verify_identity')}
        >
          <span className="font-semibold text-ze-text">{t('verify_identity')}</span>
          <span className={`text-xs font-bold px-3 py-1 rounded-full ${badge.className}`}>
            {t(badge.label as Parameters<typeof t>[0])}
          </span>
        </Link>
      </div>
    </div>
  );
}
