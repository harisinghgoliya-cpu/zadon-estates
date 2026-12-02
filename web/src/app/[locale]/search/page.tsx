'use client';
import { useState, useCallback, useRef } from 'react';
import { useTranslations, useLocale } from 'next-intl';
import Link from 'next/link';
import dynamic from 'next/dynamic';
import { useSearchListings, SearchFilters } from '@/hooks/useSearch';
import { formatPrice, rupeesToPaise } from '@/lib/price';

// Leaflet touches window/document, so it must never run during SSR.
// Dynamic import with ssr:false keeps it out of static generation entirely.
const ListingsMap = dynamic(() => import('@/components/search/ListingsMap'), {
  ssr: false,
  loading: () => <div className="h-[28rem] rounded-2xl bg-primary/5 animate-pulse" />,
});

const LISTING_TYPES = ['Plot', 'Flat', 'House', 'Land'] as const;
const SORT_OPTIONS = [
  { value: 'relevance', label: 'search.sort_relevance' },
  { value: 'price_asc', label: 'search.sort_price_asc' },
  { value: 'price_desc', label: 'search.sort_price_desc' },
  { value: 'newest', label: 'search.sort_newest' },
] as const;

export default function SearchPage() {
  const t = useTranslations();
  const locale = useLocale();
  const [searchText, setSearchText] = useState('');
  const [appliedFilters, setAppliedFilters] = useState<SearchFilters>({ pageSize: 20 });
  const [selectedTypes, setSelectedTypes] = useState<string[]>([]);
  const [priceMin, setPriceMin] = useState('');
  const [priceMax, setPriceMax] = useState('');
  const [sortBy, setSortBy] = useState('relevance');
  const debounceRef = useRef<ReturnType<typeof setTimeout> | undefined>(undefined);

  const handleSearch = useCallback((text: string) => {
    setSearchText(text);
    if (debounceRef.current) clearTimeout(debounceRef.current);
    debounceRef.current = setTimeout(() => {
      setAppliedFilters(prev => ({ ...prev, q: text || undefined }));
    }, 400);
  }, []);

  const toggleType = (type: string) =>
    setSelectedTypes(prev => {
      const next = prev.includes(type) ? prev.filter(t => t !== type) : [...prev, type];
      setAppliedFilters(f => ({ ...f, types: next.length ? next : undefined }));
      return next;
    });

  const handlePriceApply = () => {
    const min = priceMin ? rupeesToPaise(parseFloat(priceMin)) : undefined;
    const max = priceMax ? rupeesToPaise(parseFloat(priceMax)) : undefined;
    setAppliedFilters(f => ({ ...f, priceMin: min, priceMax: max }));
  };

  const handleSortChange = (value: string) => {
    setSortBy(value);
    setAppliedFilters(f => ({ ...f, sortBy: value }));
  };

  const clearAll = () => {
    setSearchText('');
    setSelectedTypes([]);
    setPriceMin('');
    setPriceMax('');
    setSortBy('relevance');
    setAppliedFilters({ pageSize: 20 });
  };

  const { data, isLoading } = useSearchListings(appliedFilters, true);
  const hasFilters = selectedTypes.length > 0 || priceMin || priceMax || sortBy !== 'relevance';

  return (
    <div className="min-h-screen bg-ze-bg">
      {/* Search header */}
      <div className="bg-primary/5 border-b border-primary/10 py-4 px-4">
        <div className="max-w-6xl mx-auto">
          <input
            type="search"
            value={searchText}
            onChange={e => handleSearch(e.target.value)}
            placeholder={t('search.placeholder')}
            className="w-full px-5 py-3 rounded-2xl border border-gray-200 text-ze-text placeholder-ze-secondary/60 outline-none focus:ring-2 focus:ring-primary/30 focus:border-primary bg-white text-base"
            aria-label={t('search.placeholder')}
            role="searchbox"
          />
        </div>
      </div>

      <div className="max-w-6xl mx-auto px-4 py-6 flex gap-6">
        {/* Filters sidebar — desktop only */}
        <aside className="w-64 flex-shrink-0 hidden lg:block">
          <div className="glass-card-solid p-5 space-y-5 sticky top-6">
            <div className="flex items-center justify-between">
              <h2 className="font-bold text-ze-text">{t('search.filters')}</h2>
              {hasFilters && (
                <button onClick={clearAll} className="text-xs text-primary hover:underline">
                  {t('search.clear')}
                </button>
              )}
            </div>

            {/* Type filter */}
            <div>
              <p className="text-xs font-semibold text-ze-secondary mb-2">{t('search.type_filter')}</p>
              <div className="flex flex-wrap gap-2">
                {LISTING_TYPES.map(type => (
                  <button
                    key={type}
                    onClick={() => toggleType(type)}
                    className={`px-3 py-1.5 rounded-full text-xs font-semibold border-2 transition-all ${
                      selectedTypes.includes(type)
                        ? 'border-primary bg-primary text-white'
                        : 'border-primary/30 text-primary hover:border-primary'
                    }`}
                    aria-pressed={selectedTypes.includes(type)}
                  >
                    {type}
                  </button>
                ))}
              </div>
            </div>

            {/* Price range */}
            <div>
              <p className="text-xs font-semibold text-ze-secondary mb-2">{t('search.price_filter')}</p>
              <div className="flex gap-2 items-center">
                <input
                  type="text"
                  inputMode="numeric"
                  value={priceMin}
                  onChange={e => setPriceMin(e.target.value)}
                  placeholder={t('search.price_min')}
                  onBlur={handlePriceApply}
                  className="w-full px-3 py-2 rounded-lg border border-gray-200 text-sm text-ze-text focus:outline-none focus:border-primary"
                />
                <span className="text-ze-secondary">–</span>
                <input
                  type="text"
                  inputMode="numeric"
                  value={priceMax}
                  onChange={e => setPriceMax(e.target.value)}
                  placeholder={t('search.price_max')}
                  onBlur={handlePriceApply}
                  className="w-full px-3 py-2 rounded-lg border border-gray-200 text-sm text-ze-text focus:outline-none focus:border-primary"
                />
              </div>
            </div>

            {/* Sort */}
            <div>
              <p className="text-xs font-semibold text-ze-secondary mb-2">{t('search.sort_label')}</p>
              <select
                value={sortBy}
                onChange={e => handleSortChange(e.target.value)}
                className="w-full px-3 py-2 rounded-lg border border-gray-200 text-sm text-ze-text focus:outline-none focus:border-primary bg-white"
                aria-label={t('search.sort_label')}
              >
                {SORT_OPTIONS.map(opt => (
                  <option key={opt.value} value={opt.value}>
                    {t(opt.label as Parameters<typeof t>[0])}
                  </option>
                ))}
              </select>
            </div>
          </div>
        </aside>

        {/* Results + map */}
        <div className="flex-1 min-w-0">
          {/* Results header */}
          <div className="flex items-center justify-between mb-4">
            <p className="text-ze-secondary text-sm">
              {isLoading
                ? t('search.searching')
                : t('search.results', { count: data?.estimatedTotal ?? 0 })}
            </p>
            {/* Mobile sort */}
            <select
              value={sortBy}
              onChange={e => handleSortChange(e.target.value)}
              className="lg:hidden px-3 py-1.5 rounded-lg border border-gray-200 text-sm text-ze-text bg-white"
              aria-label={t('search.sort_label')}
            >
              {SORT_OPTIONS.map(opt => (
                <option key={opt.value} value={opt.value}>
                  {t(opt.label as Parameters<typeof t>[0])}
                </option>
              ))}
            </select>
          </div>

          {isLoading ? (
            /* Loading skeleton */
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              {Array.from({ length: 4 }).map((_, i) => (
                <div key={i} className="glass-card-solid animate-pulse">
                  <div className="h-44 bg-gray-200 rounded-t-2xl" />
                  <div className="p-4 space-y-2">
                    <div className="h-4 bg-gray-200 rounded w-3/4" />
                    <div className="h-5 bg-gray-200 rounded w-1/2" />
                    <div className="h-3 bg-gray-200 rounded w-2/3" />
                  </div>
                </div>
              ))}
            </div>
          ) : data?.items?.length === 0 ? (
            /* Empty state */
            <div className="text-center py-16">
              <p className="text-2xl mb-2">🔍</p>
              <h3 className="font-bold text-ze-text text-lg">{t('search.no_results')}</h3>
              <p className="text-ze-secondary mt-1">{t('search.no_results_hint')}</p>
            </div>
          ) : (
            /* Results grid */
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              {data?.items?.map((item: ListingSearchResult) => (
                <Link
                  key={item.id}
                  href={`/listing/${item.id}`}
                  className="block hover:scale-[1.01] transition-transform"
                >
                  <article className="glass-card-solid overflow-hidden">
                    <div className="h-44 bg-gradient-to-br from-primary/15 to-accent/15 flex items-center justify-center">
                      <span className="text-4xl">🏠</span>
                    </div>
                    <div className="p-4">
                      <span className="inline-block bg-primary/10 text-primary text-xs font-semibold px-2 py-0.5 rounded-full mb-1">
                        {item.type}
                      </span>
                      <h3 className="font-semibold text-ze-text line-clamp-2 mb-1">{item.title}</h3>
                      <p className="text-primary font-bold text-lg">{formatPrice(item.priceInPaise)}</p>
                      <p className="text-ze-secondary text-sm mt-0.5">
                        {item.originalAreaValue} {item.originalAreaUnit} · {item.localityName}
                      </p>
                    </div>
                  </article>
                </Link>
              ))}
            </div>
          )}
        </div>

        {/* Interactive map — desktop only */}
        <aside className="w-80 flex-shrink-0 hidden xl:block">
          <div className="sticky top-6">
            <h2 className="sr-only">{t('search.map_title')}</h2>
            <ListingsMap items={data?.items ?? []} locale={locale} />
          </div>
        </aside>
      </div>
    </div>
  );
}

interface ListingSearchResult {
  id: string;
  title: string;
  type: string;
  priceInPaise: number;
  areaInSqMetres: number;
  originalAreaValue: number;
  originalAreaUnit: string;
  localityName: string;
  approvedAt: string;
}
