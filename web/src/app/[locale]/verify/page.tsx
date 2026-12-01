'use client';
import { useState } from 'react';
import { useTranslations } from 'next-intl';
import { useKycStatus, useSubmitKyc, type KycStatus } from '@/hooks/useVerification';
import { getApiError } from '@/lib/api';

function StatusBanner({ status, reviewNote }: { status: KycStatus; reviewNote?: string }) {
  const t = useTranslations('verification');
  if (status === 'Unverified') return null;

  const config: Record<
    Exclude<KycStatus, 'Unverified'>,
    { className: string; label: string }
  > = {
    PendingKyc: {
      className: 'bg-blue-50 border border-blue-200 text-blue-700',
      label: t('status_pending'),
    },
    KycVerified: {
      className: 'bg-green-50 border border-green-200 text-green-700',
      label: t('status_verified'),
    },
    KycRejected: {
      className: 'bg-red-50 border border-red-200 text-red-700',
      label: reviewNote ? `${t('status_rejected')}: ${reviewNote}` : t('status_rejected'),
    },
  };

  const c = config[status as Exclude<KycStatus, 'Unverified'>];
  return (
    <div className={`rounded-xl px-4 py-3 mb-6 text-sm font-semibold ${c.className}`} role="alert">
      {c.label}
    </div>
  );
}

export default function VerifyPage() {
  const t = useTranslations('verification');
  const { data: kycStatus, isLoading: statusLoading } = useKycStatus();
  const { mutate: submitKyc, isPending } = useSubmitKyc();

  // Aadhaar
  const [digiLockerRef, setDigiLockerRef] = useState('');
  const [aadhaarLast4, setAadhaarLast4] = useState('');
  const [aadhaarDoc, setAadhaarDoc] = useState<File | null>(null);

  // PAN
  const [pan, setPan] = useState('');
  const [panDoc, setPanDoc] = useState<File | null>(null);

  // RERA
  const [reraNumber, setReraNumber] = useState('');

  const [errors, setErrors] = useState<Record<string, string>>({});
  const [submitted, setSubmitted] = useState(false);

  function validate() {
    const e: Record<string, string> = {};
    if (!digiLockerRef.trim()) e.digiLockerRef = 'DigiLocker Reference ID is required';
    if (!/^\d{4}$/.test(aadhaarLast4)) e.aadhaarLast4 = 'Enter exactly 4 digits';
    if (!/^[A-Z]{5}[0-9]{4}[A-Z]{1}$/.test(pan)) e.pan = 'Enter a valid PAN (e.g. ABCDE1234F)';
    return e;
  }

  function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    const errs = validate();
    if (Object.keys(errs).length > 0) {
      setErrors(errs);
      return;
    }
    setErrors({});

    const formData = new FormData();
    formData.append('digiLockerReference', digiLockerRef.trim());
    formData.append('aadhaarLastFour', aadhaarLast4);
    formData.append('pan', pan);
    if (reraNumber.trim()) formData.append('reraNumber', reraNumber.trim());
    if (aadhaarDoc) formData.append('aadhaarDoc', aadhaarDoc);
    if (panDoc) formData.append('panDoc', panDoc);

    submitKyc(formData, {
      onSuccess: () => setSubmitted(true),
      onError: (err) => {
        const apiErr = getApiError(err);
        setErrors({ form: apiErr?.detail ?? 'Could not submit. Please try again.' });
      },
    });
  }

  if (statusLoading) {
    return (
      <div className="min-h-screen bg-ze-bg flex items-center justify-center">
        <div className="animate-spin rounded-full h-10 w-10 border-t-2 border-primary" aria-label="Loading" />
      </div>
    );
  }

  const currentStatus = kycStatus?.status ?? 'Unverified';
  const isAlreadySubmitted =
    currentStatus === 'PendingKyc' || currentStatus === 'KycVerified';

  if (submitted || isAlreadySubmitted) {
    return (
      <div className="min-h-screen bg-ze-bg py-10 px-4">
        <div className="max-w-2xl mx-auto">
          <h1 className="text-3xl font-bold text-ze-text mb-6">{t('title')}</h1>
          {submitted ? (
            <div className="bg-green-50 border border-green-200 text-green-700 rounded-xl px-4 py-4 text-sm font-semibold mb-4" role="alert">
              {t('submitted_success')}
            </div>
          ) : (
            <StatusBanner status={currentStatus} reviewNote={kycStatus?.reviewNote} />
          )}
          <p className="text-ze-secondary text-sm">{t('privacy_note')}</p>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-ze-bg py-10 px-4 relative overflow-hidden">
      {/* Background glows */}
      <div className="absolute top-20 left-10 w-72 h-72 bg-ze-glow-saffron rounded-full blur-3xl opacity-20 pointer-events-none" aria-hidden />
      <div className="absolute bottom-20 right-10 w-56 h-56 bg-ze-glow-teal rounded-full blur-3xl opacity-20 pointer-events-none" aria-hidden />

      <div className="relative max-w-2xl mx-auto">
        <h1 className="text-3xl font-bold text-ze-text mb-2">{t('title')}</h1>
        <p className="text-ze-secondary mb-6">{t('subtitle')}</p>

        {currentStatus === 'KycRejected' && (
          <StatusBanner status="KycRejected" reviewNote={kycStatus?.reviewNote} />
        )}

        <form onSubmit={handleSubmit} className="space-y-6" noValidate>

          {/* Aadhaar section */}
          <div className="glass-card-solid p-6">
            <h2 className="text-lg font-bold text-ze-text mb-4">{t('aadhaar_section')}</h2>

            <div className="space-y-4">
              <div>
                <label htmlFor="digiLockerRef" className="block text-sm font-semibold text-ze-secondary mb-1">
                  {t('aadhaar_ref')}
                </label>
                <input
                  id="digiLockerRef"
                  type="text"
                  value={digiLockerRef}
                  onChange={e => { setDigiLockerRef(e.target.value); setErrors(er => ({ ...er, digiLockerRef: '' })); }}
                  placeholder="e.g. DL-2024-XXXXXX"
                  autoCapitalize="characters"
                  className={`w-full px-4 py-3 rounded-xl border text-ze-text placeholder-ze-secondary/60 outline-none focus:ring-2 focus:ring-primary/30 ${errors.digiLockerRef ? 'border-red-400' : 'border-gray-200 focus:border-primary'}`}
                  aria-invalid={!!errors.digiLockerRef}
                  aria-describedby={errors.digiLockerRef ? 'digiLockerRef-error' : undefined}
                />
                {errors.digiLockerRef && (
                  <p id="digiLockerRef-error" className="text-red-500 text-xs mt-1" role="alert">{errors.digiLockerRef}</p>
                )}
              </div>

              <div>
                <label htmlFor="aadhaarLast4" className="block text-sm font-semibold text-ze-secondary mb-1">
                  {t('aadhaar_last4')}
                </label>
                <input
                  id="aadhaarLast4"
                  type="text"
                  inputMode="numeric"
                  value={aadhaarLast4}
                  onChange={e => {
                    if (/^\d{0,4}$/.test(e.target.value)) {
                      setAadhaarLast4(e.target.value);
                      setErrors(er => ({ ...er, aadhaarLast4: '' }));
                    }
                  }}
                  placeholder="XXXX"
                  maxLength={4}
                  className={`w-28 px-4 py-3 rounded-xl border text-ze-text placeholder-ze-secondary/60 outline-none focus:ring-2 focus:ring-primary/30 ${errors.aadhaarLast4 ? 'border-red-400' : 'border-gray-200 focus:border-primary'}`}
                  aria-invalid={!!errors.aadhaarLast4}
                  aria-describedby={errors.aadhaarLast4 ? 'aadhaarLast4-error' : undefined}
                />
                {errors.aadhaarLast4 && (
                  <p id="aadhaarLast4-error" className="text-red-500 text-xs mt-1" role="alert">{errors.aadhaarLast4}</p>
                )}
              </div>

              <div>
                <label htmlFor="aadhaarDoc" className="block text-sm font-semibold text-ze-secondary mb-1">
                  {t('aadhaar_doc')}
                </label>
                <label
                  htmlFor="aadhaarDoc"
                  className="flex items-center gap-3 cursor-pointer px-4 py-3 rounded-xl border-2 border-dashed border-primary/40 hover:border-primary transition-colors bg-primary/5"
                >
                  <span className="text-primary font-semibold text-sm">
                    {aadhaarDoc ? aadhaarDoc.name : 'Choose file'}
                  </span>
                </label>
                <input
                  id="aadhaarDoc"
                  type="file"
                  accept="image/*,application/pdf"
                  className="sr-only"
                  onChange={e => setAadhaarDoc(e.target.files?.[0] ?? null)}
                  aria-label={t('aadhaar_doc')}
                />
              </div>
            </div>

            <div className="mt-4 bg-primary/8 rounded-lg px-3 py-2">
              <p className="text-xs text-primary">{t('aadhaar_privacy_note')}</p>
            </div>
          </div>

          {/* PAN section */}
          <div className="glass-card-solid p-6">
            <h2 className="text-lg font-bold text-ze-text mb-4">{t('pan_section')}</h2>

            <div className="space-y-4">
              <div>
                <label htmlFor="pan" className="block text-sm font-semibold text-ze-secondary mb-1">
                  {t('pan_number')}
                </label>
                <input
                  id="pan"
                  type="text"
                  value={pan}
                  onChange={e => { setPan(e.target.value.toUpperCase()); setErrors(er => ({ ...er, pan: '' })); }}
                  placeholder="ABCDE1234F"
                  maxLength={10}
                  className={`w-full px-4 py-3 rounded-xl border text-ze-text placeholder-ze-secondary/60 outline-none focus:ring-2 focus:ring-primary/30 ${errors.pan ? 'border-red-400' : 'border-gray-200 focus:border-primary'}`}
                  aria-invalid={!!errors.pan}
                  aria-describedby={errors.pan ? 'pan-error' : undefined}
                />
                {errors.pan && (
                  <p id="pan-error" className="text-red-500 text-xs mt-1" role="alert">{errors.pan}</p>
                )}
              </div>

              <div>
                <label htmlFor="panDoc" className="block text-sm font-semibold text-ze-secondary mb-1">
                  {t('pan_doc')}
                </label>
                <label
                  htmlFor="panDoc"
                  className="flex items-center gap-3 cursor-pointer px-4 py-3 rounded-xl border-2 border-dashed border-primary/40 hover:border-primary transition-colors bg-primary/5"
                >
                  <span className="text-primary font-semibold text-sm">
                    {panDoc ? panDoc.name : 'Choose file'}
                  </span>
                </label>
                <input
                  id="panDoc"
                  type="file"
                  accept="image/*,application/pdf"
                  className="sr-only"
                  onChange={e => setPanDoc(e.target.files?.[0] ?? null)}
                  aria-label={t('pan_doc')}
                />
              </div>
            </div>
          </div>

          {/* RERA section */}
          <div className="glass-card-solid p-6">
            <h2 className="text-lg font-bold text-ze-text mb-1">{t('rera_section')}</h2>
            <p className="text-xs text-ze-secondary mb-4">{t('rera_note')}</p>

            <div>
              <label htmlFor="reraNumber" className="block text-sm font-semibold text-ze-secondary mb-1">
                {t('rera_number')}
              </label>
              <input
                id="reraNumber"
                type="text"
                value={reraNumber}
                onChange={e => setReraNumber(e.target.value)}
                placeholder="e.g. RAJ/A/2024/XXXXX"
                className="w-full px-4 py-3 rounded-xl border border-gray-200 focus:border-primary text-ze-text placeholder-ze-secondary/60 outline-none focus:ring-2 focus:ring-primary/30"
                aria-label={t('rera_number')}
              />
            </div>
          </div>

          {/* Privacy statement */}
          <div className="bg-primary/8 rounded-xl px-4 py-3">
            <p className="text-xs text-primary leading-relaxed">{t('privacy_note')}</p>
          </div>

          {errors.form && (
            <p className="text-red-500 text-sm text-center" role="alert">{errors.form}</p>
          )}

          {/* Submit button */}
          <button
            type="submit"
            disabled={isPending}
            className="w-full btn-accent disabled:opacity-40 disabled:cursor-not-allowed py-4 text-base font-bold"
            aria-busy={isPending}
          >
            {isPending ? t('submitting') : t('submit')}
          </button>

        </form>
      </div>
    </div>
  );
}
