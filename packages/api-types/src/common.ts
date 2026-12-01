// GEN-API-04: Cursor-based pagination
export interface PaginatedResponse<T> {
  items: T[];
  nextCursor: string | null;
  totalCount?: number;
}

// GEN-API-03: Money is paise (bigint-compatible)
export type Paise = number;

export function formatPrice(paise: Paise, locale: 'en' | 'hi' = 'en'): string {
  const rupees = paise / 100;
  if (rupees >= 10_000_000) return `₹${(rupees / 10_000_000).toFixed(1)} Cr`;
  if (rupees >= 100_000) return `₹${(rupees / 100_000).toFixed(0)} L`;
  return `₹${rupees.toLocaleString('en-IN')}`;
}

// Area units (GEN-VAL-04)
export type AreaUnit = 'sqm' | 'sqft' | 'gaj' | 'bigha' | 'biswa' | 'acre';

export interface AreaValue {
  sqm: number;          // canonical storage value
  original: number;     // what the user typed
  unit: AreaUnit;       // what unit the user typed in
}

export function formatArea(area: AreaValue, preferUnit?: AreaUnit): string {
  const unit = preferUnit ?? area.unit;
  switch (unit) {
    case 'gaj': return `${Math.round(area.original)} गज`;
    case 'bigha': return `${area.original.toFixed(2)} बीघा`;
    case 'sqft': return `${Math.round(area.original)} sq ft`;
    case 'acre': return `${area.original.toFixed(2)} acre`;
    default: return `${area.sqm.toFixed(0)} sq m`;
  }
}
