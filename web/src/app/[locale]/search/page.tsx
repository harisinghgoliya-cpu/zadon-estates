import { useTranslations } from 'next-intl';
import type { Metadata } from 'next';
import { SearchBar } from '@/components/search/SearchBar';
import { CategoryChips } from '@/components/listing/CategoryChips';
import { SlidersHorizontal } from 'lucide-react';

export async function generateMetadata({
  params,
  searchParams,
}: {
  params: Promise<{ locale: string }>;
  searchParams: Promise<{ q?: string; type?: string }>;
}): Promise<Metadata> {
  const { locale } = await params;
  const { q, type } = await searchParams;
  const query = q ?? type ?? (locale === 'hi' ? 'सीकर में प्रॉपर्टी' : 'Properties in Sikar');
  return {
    title: `${query} — Zadon Estates`,
    description: `Search results for ${query} in Sikar, Rajasthan.`,
  };
}

// eslint-disable-next-line @typescript-eslint/no-unused-vars
export default function SearchPage(_: unknown) {
  const t = useTranslations('search');
  const homeT = useTranslations('home');

  return (
    <div className="min-h-screen bg-ze-bg">
      {/* Search header */}
      <div className="bg-primary/5 border-b border-primary/10 px-4 py-6">
        <div className="max-w-6xl mx-auto space-y-4">
          <SearchBar
            placeholder={homeT('search_placeholder')}
            buttonText={homeT('search_button')}
          />
          <CategoryChips />
        </div>
      </div>

      {/* Results area */}
      <div className="max-w-6xl mx-auto px-4 py-8">
        <div className="flex items-center justify-between mb-6">
          <h1 className="text-xl font-bold text-ze-text">{t('title')}</h1>
          <button className="glass-card-solid px-4 py-2 flex items-center gap-2 text-sm text-ze-secondary hover:text-primary transition-colors">
            <SlidersHorizontal size={16} />
            {t('filters')}
          </button>
        </div>

        {/* Placeholder grid — Sprint 0 */}
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-5">
          {Array.from({ length: 6 }).map((_, i) => (
            <div key={i} className="glass-card-solid overflow-hidden animate-pulse">
              <div className="h-48 bg-ze-secondary/10" />
              <div className="p-4 space-y-2">
                <div className="h-6 bg-ze-secondary/10 rounded w-1/2" />
                <div className="h-4 bg-ze-secondary/10 rounded w-1/3" />
                <div className="h-4 bg-ze-secondary/10 rounded w-3/4" />
                <div className="h-4 bg-ze-secondary/10 rounded w-2/3" />
              </div>
            </div>
          ))}
        </div>

        <p className="text-center text-ze-secondary mt-8 text-sm">
          {/* Sprint 0: API integration pending */}
          {t('no_results')} — connect backend API in Sprint 1
        </p>
      </div>
    </div>
  );
}
