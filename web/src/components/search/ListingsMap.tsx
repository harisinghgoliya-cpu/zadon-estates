'use client';
import { useEffect, useMemo } from 'react';
import { useTranslations } from 'next-intl';
import Link from 'next/link';
import { MapContainer, TileLayer, Marker, Popup, useMap } from 'react-leaflet';
import L from 'leaflet';
import 'leaflet/dist/leaflet.css';
import { formatPrice } from '@/lib/price';

// Sikar city centre
const SIKAR_CENTER: [number, number] = [27.6094, 75.1399];
const DEFAULT_ZOOM = 12;

// Brand-coloured teardrop pin as an inline SVG divIcon.
// Avoids the well-known Leaflet default-marker broken-image-path issue under
// webpack/Next (which rewrites asset URLs) because there are no external image
// deps at all — the pin is pure HTML/SVG.
const pinIcon = L.divIcon({
  className: 'ze-map-pin',
  html: `
    <div style="transform: translate(-50%, -100%);">
      <svg width="30" height="42" viewBox="0 0 30 42" xmlns="http://www.w3.org/2000/svg">
        <path d="M15 0C6.7 0 0 6.7 0 15c0 10.5 15 27 15 27s15-16.5 15-27C30 6.7 23.3 0 15 0z"
          fill="#0F5F5A" stroke="#E8913A" stroke-width="2.5"/>
        <circle cx="15" cy="15" r="5.5" fill="#F3ECE2"/>
      </svg>
    </div>
  `,
  iconSize: [30, 42],
  iconAnchor: [0, 0],
});

interface MappedItem {
  id: string;
  title: string;
  priceInPaise: number;
  type: string;
  localityName: string;
  lat: number;
  lng: number;
}

interface ListingsMapProps {
  items: Array<{
    id: string;
    title: string;
    priceInPaise: number;
    latitude?: number | null;
    longitude?: number | null;
    type: string;
    localityName: string;
  }>;
  locale: string;
}

// Fit the map to the markers when there are any, otherwise stay on Sikar.
function FitToMarkers({ points }: { points: Array<[number, number]> }) {
  const map = useMap();
  useEffect(() => {
    if (points.length === 0) return;
    if (points.length === 1) {
      map.setView(points[0], 14);
      return;
    }
    map.fitBounds(L.latLngBounds(points), { padding: [40, 40], maxZoom: 15 });
  }, [map, points]);
  return null;
}

export default function ListingsMap({ items, locale }: ListingsMapProps) {
  const t = useTranslations('search');

  const mapped: MappedItem[] = useMemo(
    () =>
      items
        .filter(
          (i): i is typeof i & { latitude: number; longitude: number } =>
            i.latitude != null && i.longitude != null,
        )
        .map(i => ({
          id: i.id,
          title: i.title,
          priceInPaise: i.priceInPaise,
          type: i.type,
          localityName: i.localityName,
          lat: i.latitude,
          lng: i.longitude,
        })),
    [items],
  );

  const points = useMemo<Array<[number, number]>>(
    () => mapped.map(m => [m.lat, m.lng]),
    [mapped],
  );

  return (
    <div className="relative h-[28rem] rounded-2xl overflow-hidden">
      <MapContainer
        center={SIKAR_CENTER}
        zoom={DEFAULT_ZOOM}
        scrollWheelZoom={false}
        className="h-full w-full"
        aria-label={t('map_title')}
      >
        <TileLayer
          url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
          attribution="&copy; OpenStreetMap contributors"
        />
        <FitToMarkers points={points} />
        {mapped.map(m => (
          <Marker key={m.id} position={[m.lat, m.lng]} icon={pinIcon}>
            <Popup>
              <div className="space-y-1">
                <p className="font-semibold text-ze-text leading-tight">{m.title}</p>
                <p className="text-primary font-bold">{formatPrice(m.priceInPaise)}</p>
                <p className="text-ze-secondary text-xs">
                  {m.type} · {m.localityName}
                </p>
                <Link
                  href={`/${locale}/listing/${m.id}`}
                  className="text-primary text-xs font-semibold underline"
                >
                  {t('view_details')}
                </Link>
              </div>
            </Popup>
          </Marker>
        ))}
      </MapContainer>

      {mapped.length === 0 && (
        <div className="absolute inset-x-0 bottom-0 z-[500] bg-white/90 backdrop-blur-sm border-t border-primary/10 px-4 py-2 text-center pointer-events-none">
          <p className="text-ze-secondary text-xs font-medium">{t('no_mapped_listings')}</p>
        </div>
      )}
    </div>
  );
}
