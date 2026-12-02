import { useTranslations } from 'next-intl';
import { SearchBar } from '@/components/search/SearchBar';
import { CategoryChips } from '@/components/listing/CategoryChips';
import { PropertyCard } from '@/components/listing/PropertyCard';
import Link from 'next/link';

// Mock data for Sprint 0 scaffold — will be replaced with API calls
const MOCK_PROPERTIES = [
  {
    id: 'mock-1',
    title: 'Residential Plot near RIICO',
    pricePaise: 2500000 * 100,
    areaOriginal: 150,
    areaUnit: 'Sq Yd',
    type: 'Plot',
    locality: 'Nehru Colony',
    verificationLevel: 2,
  },
  {
    id: 'mock-2',
    title: '2 BHK Flat in Pawan Vihar',
    pricePaise: 4200000 * 100,
    areaOriginal: 850,
    areaUnit: 'Sq Ft',
    type: 'Flat',
    locality: 'Pawan Vihar',
    verificationLevel: 1,
  },
  {
    id: 'mock-3',
    title: 'Corner Plot with Registry',
    pricePaise: 1800000 * 100,
    areaOriginal: 100,
    areaUnit: 'Sq Yd',
    type: 'Plot',
    locality: 'Shastri Nagar',
    verificationLevel: 3,
  },
];

export default function HomePage({ params }: { params: Promise<{ locale: string }> }) {
  const t = useTranslations('home');

  return (
    <div className="min-h-screen bg-ze-bg">
      {/* Hero section */}
      <section className="relative py-16 px-4 overflow-hidden">
        {/* Background glows */}
        <div className="absolute inset-0 pointer-events-none" aria-hidden>
          <div className="absolute top-10 left-[10%] w-72 h-72 bg-[#F2A65A] rounded-full blur-3xl opacity-25" />
          <div className="absolute top-20 right-[10%] w-56 h-56 bg-[#2C8C84] rounded-full blur-3xl opacity-20" />
        </div>

        <div className="relative max-w-2xl mx-auto text-center space-y-5">
          <h1 className="text-3xl sm:text-4xl lg:text-5xl font-bold text-ze-text leading-tight">
            {t('hero_title')}
          </h1>
          <p className="text-ze-secondary text-base sm:text-lg max-w-lg mx-auto">
            {t('hero_subtitle')}
          </p>
          <SearchBar
            placeholder={t('search_placeholder')}
            buttonText={t('search_button')}
          />
        </div>
      </section>

      {/* Category chips */}
      <section className="max-w-6xl mx-auto px-4 py-6">
        <CategoryChips />
      </section>

      {/* Featured listings */}
      <section className="max-w-6xl mx-auto px-4 py-8">
        <div className="flex items-center justify-between mb-6">
          <h2 className="text-xl font-bold text-ze-text">{t('featured_title')}</h2>
          <HomeBrowseAll locale={params} browseAllLabel={t('browse_all')} />
        </div>
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-5">
          {MOCK_PROPERTIES.map((p) => (
            <LocalePropertyCard key={p.id} property={p} localeParams={params} />
          ))}
        </div>
      </section>

      {/* Trust strip */}
      <section className="bg-primary/5 border-t border-primary/10 mt-12 py-10 px-4">
        <div className="max-w-6xl mx-auto grid grid-cols-2 sm:grid-cols-4 gap-6 text-center">
          {[
            { label: 'Verified Listings', value: '500+' },
            { label: 'Localities Covered', value: '40+' },
            { label: 'Sellers Trusted', value: '300+' },
            { label: 'City', value: 'Sikar' },
          ].map(({ label, value }) => (
            <div key={label}>
              <p className="text-2xl font-bold text-primary">{value}</p>
              <p className="text-ze-secondary text-sm mt-1">{label}</p>
            </div>
          ))}
        </div>
      </section>
    </div>
  );
}

// Server component helpers to pass locale to client components
async function HomeBrowseAll({
  locale,
  browseAllLabel,
}: {
  locale: Promise<{ locale: string }>;
  browseAllLabel: string;
}) {
  const { locale: loc } = await locale;
  return (
    <Link href={`/${loc}/search`} className="text-primary font-medium text-sm hover:underline">
      {browseAllLabel} →
    </Link>
  );
}

async function LocalePropertyCard({
  property,
  localeParams,
}: {
  property: (typeof MOCK_PROPERTIES)[0];
  localeParams: Promise<{ locale: string }>;
}) {
  const { locale } = await localeParams;
  return <PropertyCard {...property} locale={locale} />;
}
