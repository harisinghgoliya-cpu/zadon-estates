import Image from 'next/image';
import Link from 'next/link';
import { MapPin, CheckCircle } from 'lucide-react';

interface PropertyCardProps {
  id: string;
  title: string;
  pricePaise: number;
  areaOriginal: number;
  areaUnit: string;
  type: string;
  locality: string;
  verificationLevel: number;
  coverPhotoUrl?: string;
  locale: string;
}

export function formatPrice(paise: number): string {
  const r = paise / 100;
  if (r >= 10_000_000) return `₹${(r / 10_000_000).toFixed(1)} Cr`;
  if (r >= 100_000) return `₹${(r / 100_000).toFixed(0)} L`;
  return `₹${r.toLocaleString('en-IN')}`;
}

export function PropertyCard({
  id,
  title,
  pricePaise,
  areaOriginal,
  areaUnit,
  type,
  locality,
  verificationLevel,
  coverPhotoUrl,
  locale,
}: PropertyCardProps) {
  return (
    <Link href={`/${locale}/listing/${id}`}>
      <article className="glass-card-solid overflow-hidden hover:shadow-xl transition-shadow cursor-pointer group">
        {/* Photo */}
        <div className="relative h-48 bg-ze-glow-sand overflow-hidden">
          {coverPhotoUrl ? (
            <Image
              src={coverPhotoUrl}
              alt={title}
              fill
              className="object-cover group-hover:scale-105 transition-transform duration-300"
              sizes="(max-width: 768px) 100vw, (max-width: 1280px) 50vw, 33vw"
            />
          ) : (
            <div className="absolute inset-0 flex items-center justify-center text-ze-secondary/40">
              <span className="text-5xl">🏘</span>
            </div>
          )}
          {verificationLevel > 0 && (
            <span className="absolute top-2 left-2 bg-primary text-white text-xs px-2 py-1 rounded-full font-semibold flex items-center gap-1">
              <CheckCircle size={12} />
              Verified
            </span>
          )}
          <span className="absolute top-2 right-2 bg-black/50 text-white text-xs px-2 py-1 rounded-full">
            {type}
          </span>
        </div>

        {/* Content */}
        <div className="p-4">
          <p className="price-tag">{formatPrice(pricePaise)}</p>
          <p className="text-ze-secondary text-sm mt-0.5">
            {areaOriginal} {areaUnit}
          </p>
          <h3 className="font-semibold text-ze-text mt-2 truncate">{title}</h3>
          <p className="text-ze-secondary text-sm truncate flex items-center gap-1 mt-1">
            <MapPin size={12} />
            {locality}, Sikar
          </p>
        </div>
      </article>
    </Link>
  );
}
