import type { Metadata } from 'next';
import { useTranslations } from 'next-intl';
import { Phone, Share2, MapPin, CheckCircle, ChevronLeft } from 'lucide-react';
import Link from 'next/link';

export async function generateMetadata({
  params,
}: {
  params: Promise<{ locale: string; id: string }>;
}): Promise<Metadata> {
  const { id } = await params;
  return {
    title: `Property ${id} — Zadon Estates`,
    description: 'Verified property listing in Sikar, Rajasthan.',
  };
}

export default function ListingDetailPage({
  params,
}: {
  params: Promise<{ locale: string; id: string }>;
}) {
  const t = useTranslations('listing');

  return (
    <div className="min-h-screen bg-ze-bg">
      {/* Back nav */}
      <BackNav params={params} />

      {/* Photo placeholder */}
      <div className="max-w-4xl mx-auto px-4 mt-4">
        <div className="rounded-[20px] overflow-hidden h-64 sm:h-96 bg-ze-glow-sand relative flex items-center justify-center">
          <span className="text-7xl">🏘</span>
          <span className="absolute top-4 left-4 bg-primary text-white text-sm px-3 py-1.5 rounded-full font-semibold flex items-center gap-1.5">
            <CheckCircle size={14} />
            {/* Sprint 0: verification level from API */}
            Verified
          </span>
        </div>
      </div>

      {/* Content */}
      <div className="max-w-4xl mx-auto px-4 py-6 grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Main details */}
        <div className="lg:col-span-2 space-y-4">
          <div className="glass-card-solid p-6 space-y-3">
            {/* Sprint 0: data from API */}
            <div className="h-8 bg-ze-secondary/10 rounded w-1/3 animate-pulse" />
            <div className="h-5 bg-ze-secondary/10 rounded w-1/4 animate-pulse" />
            <h1 className="text-xl font-bold text-ze-text mt-2">
              {/* Sprint 0 placeholder */}
              Residential Plot — Sikar
            </h1>
            <p className="text-ze-secondary flex items-center gap-1.5 text-sm">
              <MapPin size={14} />
              Nehru Colony, Sikar
            </p>
          </div>

          <div className="glass-card-solid p-6">
            <h2 className="font-semibold text-ze-text mb-3">{t('area')} &amp; {t('type')}</h2>
            <div className="grid grid-cols-2 gap-4">
              {[t('area'), t('type'), t('price'), t('verified_level')].map((label) => (
                <div key={label}>
                  <p className="text-xs text-ze-secondary uppercase tracking-wide">{label}</p>
                  <div className="h-5 bg-ze-secondary/10 rounded w-24 mt-1 animate-pulse" />
                </div>
              ))}
            </div>
          </div>
        </div>

        {/* Sidebar CTA */}
        <div className="space-y-4">
          <div className="glass-card-solid p-5 space-y-3">
            <p className="text-xs text-ze-secondary uppercase tracking-wide">{t('posted_by')}</p>
            <div className="flex items-center gap-3">
              <div className="w-10 h-10 rounded-full bg-primary/20 flex items-center justify-center text-primary font-bold">
                S
              </div>
              <div>
                <div className="h-4 bg-ze-secondary/10 rounded w-24 animate-pulse" />
                <div className="h-3 bg-ze-secondary/10 rounded w-16 mt-1 animate-pulse" />
              </div>
            </div>
            <button className="btn-primary w-full flex items-center justify-center gap-2">
              <Phone size={16} />
              {t('contact')}
            </button>
            <button className="w-full flex items-center justify-center gap-2 text-ze-secondary border border-ze-secondary/30 py-3 px-6 rounded-full hover:border-primary hover:text-primary transition-colors font-semibold">
              <Share2 size={16} />
              {t('share')}
            </button>
          </div>
        </div>
      </div>
    </div>
  );
}

async function BackNav({ params }: { params: Promise<{ locale: string; id: string }> }) {
  const { locale } = await params;
  return (
    <div className="max-w-4xl mx-auto px-4 pt-4">
      <Link
        href={`/${locale}/search`}
        className="inline-flex items-center gap-1 text-ze-secondary hover:text-primary text-sm font-medium transition-colors"
      >
        <ChevronLeft size={16} />
        Back to Search
      </Link>
    </div>
  );
}
