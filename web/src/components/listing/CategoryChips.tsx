'use client';

import { useTranslations, useLocale } from 'next-intl';
import { useRouter } from 'next/navigation';

const categories = [
  { key: 'Plot', labelKey: 'category_plot' as const, emoji: '🏗' },
  { key: 'Flat', labelKey: 'category_flat' as const, emoji: '🏢' },
  { key: 'House', labelKey: 'category_house' as const, emoji: '🏠' },
  { key: 'Land', labelKey: 'category_land' as const, emoji: '🌾' },
];

export function CategoryChips() {
  const t = useTranslations('home');
  const router = useRouter();
  const locale = useLocale();

  return (
    <div className="flex gap-3 flex-wrap justify-center sm:justify-start">
      {categories.map(({ key, labelKey, emoji }) => (
        <button
          key={key}
          onClick={() => router.push(`/${locale}/search?type=${key}`)}
          className="glass-card-solid px-5 py-3 font-medium text-primary hover:bg-primary hover:text-white transition-colors flex items-center gap-2"
        >
          <span className="text-lg">{emoji}</span>
          <span>{t(labelKey)}</span>
        </button>
      ))}
    </div>
  );
}
