'use client';
import { useState } from 'react';
import { useTranslations, useLocale } from 'next-intl';
import { useRouter } from 'next/navigation';
import { useCreateListing } from '@/hooks/useListings';
import { getApiError } from '@/lib/api';
import { formatPrice, rupeesToPaise } from '@/lib/price';

const LISTING_TYPES = ['Plot', 'Flat', 'House', 'Land'] as const;
const AREA_UNITS = ['Gaj', 'SqFt', 'Bigha', 'Biswa', 'SqMetres', 'Acre'] as const;

// TODO [ZE-002]: Replace with actual UUIDs from master data API
const SIKAR_CITY_ID = '00000000-0000-0000-0000-000000000001';
const SIKAR_DEFAULT_LOCALITY = '00000000-0000-0000-0000-000000000002';

export default function PostListingPage() {
  const t = useTranslations('listings');
  const router = useRouter();
  const locale = useLocale();
  const [isAuthenticated] = useState<boolean>(() => {
    if (typeof window === 'undefined') return false;
    return !!sessionStorage.getItem('access_token');
  });
  const [type, setType] = useState<string>('');
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [priceInput, setPriceInput] = useState('');
  const [areaValue, setAreaValue] = useState('');
  const [areaUnit, setAreaUnit] = useState('Gaj');
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saved, setSaved] = useState(false);
  const { mutate: createListing, isPending } = useCreateListing();

  if (!isAuthenticated) {
    return (
      <div className="min-h-screen bg-ze-bg flex items-center justify-center px-4">
        <div className="text-center">
          <p className="text-ze-text text-lg mb-4">Sign in to post a listing</p>
          <button onClick={() => router.push(`/${locale}/sign-in`)} className="btn-primary">Sign In</button>
        </div>
      </div>
    );
  }

  const validate = () => {
    const e: Record<string, string> = {};
    if (!type) e.type = 'Select property type';
    if (title.trim().length < 10) e.title = 'Title must be at least 10 characters';
    if (title.trim().length > 100) e.title = 'Title cannot exceed 100 characters';
    if (description.trim().length < 50) e.description = 'Description must be at least 50 characters';
    if (description.trim().length > 2000) e.description = 'Description cannot exceed 2000 characters';
    const price = parseFloat(priceInput.replace(/,/g, ''));
    if (!price || price <= 0) e.price = 'Enter a valid price';
    const area = parseFloat(areaValue);
    if (!area || area <= 0) e.area = 'Enter a valid area';
    setErrors(e);
    return Object.keys(e).length === 0;
  };

  const handleSaveDraft = (e: React.FormEvent) => {
    e.preventDefault();
    if (!validate()) return;
    const price = parseFloat(priceInput.replace(/,/g, ''));
    createListing(
      {
        cityId: SIKAR_CITY_ID,
        localityId: SIKAR_DEFAULT_LOCALITY,
        type,
        title: title.trim(),
        description: description.trim(),
        priceInPaise: rupeesToPaise(price),
        originalAreaValue: parseFloat(areaValue),
        originalAreaUnit: areaUnit,
      },
      {
        onSuccess: () => setSaved(true),
        onError: (err) => {
          const apiErr = getApiError(err);
          setErrors({ form: apiErr?.detail ?? 'Could not save listing. Please try again.' });
        },
      }
    );
  };

  if (saved) {
    return (
      <div className="min-h-screen bg-ze-bg flex items-center justify-center px-4">
        <div className="glass-card-solid p-8 text-center max-w-sm w-full">
          <div className="text-5xl mb-4">✅</div>
          <h2 className="text-xl font-bold text-ze-text mb-2">{t('draft_saved')}</h2>
          <p className="text-ze-secondary mb-6">Add photos and submit for review when ready.</p>
          <button onClick={() => setSaved(false)} className="btn-primary w-full">Post Another</button>
        </div>
      </div>
    );
  }

  const priceInRupees = parseFloat(priceInput.replace(/,/g, ''));
  const pricePreview = !isNaN(priceInRupees) && priceInRupees > 0
    ? formatPrice(rupeesToPaise(priceInRupees)) : null;

  return (
    <div className="min-h-screen bg-ze-bg py-8 px-4">
      <div className="max-w-2xl mx-auto">
        <h1 className="text-3xl font-bold text-ze-text mb-6">{t('post_title')}</h1>

        <form onSubmit={handleSaveDraft} className="space-y-5">
          {/* Type */}
          <div className="glass-card-solid p-5">
            <label className="block text-sm font-semibold text-ze-secondary mb-3">{t('type_label')}</label>
            <div className="flex flex-wrap gap-2">
              {LISTING_TYPES.map(lt => (
                <button key={lt} type="button" onClick={() => { setType(lt); setErrors(e => ({ ...e, type: '' })); }}
                  className={`px-5 py-2.5 rounded-full border-2 font-semibold text-sm transition-all ${type === lt ? 'border-primary bg-primary text-white' : 'border-primary/40 text-primary hover:border-primary'}`}
                  aria-pressed={type === lt}>
                  {t(`type_${lt.toLowerCase()}` as Parameters<typeof t>[0])}
                </button>
              ))}
            </div>
            {errors.type && <p className="text-red-500 text-sm mt-1" role="alert">{errors.type}</p>}
          </div>

          {/* Title */}
          <div className="glass-card-solid p-5">
            <label className="block text-sm font-semibold text-ze-secondary mb-1">{t('title_label')}</label>
            <input type="text" value={title} onChange={e => { setTitle(e.target.value); setErrors(er => ({ ...er, title: '' })); }}
              placeholder={t('title_placeholder')} maxLength={100}
              className={`w-full px-4 py-3 rounded-xl border text-ze-text placeholder-ze-secondary/60 outline-none focus:ring-2 focus:ring-primary/30 ${errors.title ? 'border-red-400' : 'border-gray-200 focus:border-primary'}`}
              aria-invalid={!!errors.title} />
            <div className="flex justify-between mt-1">
              {errors.title ? <p className="text-red-500 text-xs" role="alert">{errors.title}</p> : <span />}
              <span className="text-xs text-ze-secondary">{title.length}/100</span>
            </div>
          </div>

          {/* Description */}
          <div className="glass-card-solid p-5">
            <label className="block text-sm font-semibold text-ze-secondary mb-1">{t('description_label')}</label>
            <textarea value={description} onChange={e => { setDescription(e.target.value); setErrors(er => ({ ...er, description: '' })); }}
              placeholder={t('description_placeholder')} maxLength={2000} rows={5}
              className={`w-full px-4 py-3 rounded-xl border text-ze-text placeholder-ze-secondary/60 outline-none focus:ring-2 focus:ring-primary/30 resize-none ${errors.description ? 'border-red-400' : 'border-gray-200 focus:border-primary'}`}
              aria-invalid={!!errors.description} />
            <div className="flex justify-between mt-1">
              {errors.description ? <p className="text-red-500 text-xs" role="alert">{errors.description}</p> : <span />}
              <span className="text-xs text-ze-secondary">{description.length}/2000</span>
            </div>
          </div>

          {/* Price */}
          <div className="glass-card-solid p-5">
            <label className="block text-sm font-semibold text-ze-secondary mb-1">{t('price_label_input')}</label>
            <input type="text" inputMode="numeric" value={priceInput}
              onChange={e => { setPriceInput(e.target.value); setErrors(er => ({ ...er, price: '' })); }}
              placeholder={t('price_placeholder')}
              className={`w-full px-4 py-3 rounded-xl border text-ze-text placeholder-ze-secondary/60 outline-none focus:ring-2 focus:ring-primary/30 ${errors.price ? 'border-red-400' : 'border-gray-200 focus:border-primary'}`} />
            {pricePreview && <p className="text-primary font-bold mt-1">{pricePreview}</p>}
            {errors.price && <p className="text-red-500 text-xs mt-1" role="alert">{errors.price}</p>}
          </div>

          {/* Area */}
          <div className="glass-card-solid p-5">
            <label className="block text-sm font-semibold text-ze-secondary mb-3">{t('area_label')}</label>
            <div className="flex gap-3 items-start">
              <input type="text" inputMode="decimal" value={areaValue}
                onChange={e => { setAreaValue(e.target.value); setErrors(er => ({ ...er, area: '' })); }}
                placeholder={t('area_value_placeholder')}
                className={`w-32 px-4 py-3 rounded-xl border text-ze-text placeholder-ze-secondary/60 outline-none focus:ring-2 focus:ring-primary/30 ${errors.area ? 'border-red-400' : 'border-gray-200 focus:border-primary'}`} />
              <div className="flex flex-wrap gap-2">
                {AREA_UNITS.map(u => (
                  <button key={u} type="button" onClick={() => setAreaUnit(u)}
                    className={`px-3 py-2 rounded-full border text-xs font-semibold transition-all ${areaUnit === u ? 'border-primary bg-primary/10 text-primary' : 'border-gray-200 text-ze-secondary hover:border-primary/40'}`}
                    aria-pressed={areaUnit === u}>{u}</button>
                ))}
              </div>
            </div>
            {errors.area && <p className="text-red-500 text-xs mt-1" role="alert">{errors.area}</p>}
          </div>

          {errors.form && <p className="text-red-500 text-sm text-center" role="alert">{errors.form}</p>}

          <button type="submit" disabled={isPending}
            className="w-full btn-primary disabled:opacity-40 disabled:cursor-not-allowed">
            {isPending ? t('saving') : t('save_draft')}
          </button>
        </form>
      </div>
    </div>
  );
}
