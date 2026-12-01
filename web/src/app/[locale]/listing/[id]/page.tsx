'use client';
import { useParams } from 'next/navigation';
import { useTranslations } from 'next-intl';
import { useListing } from '@/hooks/useListings';
import { formatPrice } from '@/lib/price';

export default function ListingDetailPage() {
  const { id } = useParams<{ id: string }>();
  const t = useTranslations('listings');
  const { data: listing, isLoading, error } = useListing(id);

  if (isLoading) return (
    <div className="min-h-screen bg-ze-bg flex items-center justify-center">
      <div className="animate-pulse text-ze-secondary">Loading...</div>
    </div>
  );

  if (error || !listing) return (
    <div className="min-h-screen bg-ze-bg flex items-center justify-center">
      <p className="text-ze-secondary">Listing not found.</p>
    </div>
  );

  return (
    <div className="min-h-screen bg-ze-bg">
      {/* Photo gallery placeholder */}
      <div className="w-full h-64 bg-gradient-to-br from-primary/20 to-accent/20 flex items-center justify-center">
        <span className="text-6xl">🏠</span>
      </div>

      <div className="max-w-2xl mx-auto px-4 py-6 space-y-4">
        {/* Price + type badge */}
        <div className="flex items-start justify-between gap-4">
          <div>
            <span className="inline-block bg-primary/10 text-primary text-xs font-semibold px-3 py-1 rounded-full mb-2">
              {t(`type_${listing.type?.toLowerCase()}` as Parameters<typeof t>[0])}
            </span>
            <h1 className="text-2xl font-bold text-ze-text">{listing.title}</h1>
          </div>
          <div className="text-right flex-shrink-0">
            <p className="text-2xl font-bold text-primary">{formatPrice(listing.priceInPaise)}</p>
          </div>
        </div>

        {/* Area */}
        <div className="glass-card-solid p-4 flex gap-6">
          <div>
            <p className="text-xs text-ze-secondary">{t('area_label')}</p>
            <p className="font-semibold text-ze-text">{listing.originalAreaValue} {listing.originalAreaUnit}</p>
          </div>
        </div>

        {/* Description */}
        <div className="glass-card-solid p-4">
          <h2 className="font-semibold text-ze-text mb-2">{t('description_label')}</h2>
          <p className="text-ze-secondary leading-relaxed">{listing.description}</p>
        </div>

        {/* Contact CTA */}
        <button className="w-full btn-accent">
          {t('contact_agent')}
        </button>
      </div>
    </div>
  );
}
