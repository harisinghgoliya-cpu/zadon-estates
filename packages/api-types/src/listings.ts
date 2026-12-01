import type { AreaValue, Paise } from './common';

// LST-R01: Listing types
export type ListingType =
  | 'Plot' | 'Flat' | 'House' | 'Villa' | 'BuilderFloor'
  | 'AgriculturalLand' | 'CommercialLand' | 'IndustrialLand'
  | 'Shop' | 'Office' | 'Warehouse';

export type ListingPurpose = 'Sale' | 'Rent';

// Listing lifecycle states (rulebook 7.4)
export type ListingStatus =
  | 'Draft' | 'InReview' | 'Live' | 'Paused'
  | 'Expired' | 'Sold' | 'Archived' | 'Removed'
  | 'Rejected' | 'Deleted';

// Verification levels (rulebook section 10)
export type VerificationLevel = 0 | 1 | 2 | 3 | 4;

export const VerificationBadgeText: Record<VerificationLevel, { en: string; hi: string }> = {
  0: { en: '', hi: '' },
  1: { en: 'ID Verified', hi: 'आईडी सत्यापित' },
  2: { en: 'Docs Verified', hi: 'दस्तावेज़ सत्यापित' },
  3: { en: 'Site Verified', hi: 'साइट सत्यापित' },
  4: { en: 'Title Report', hi: 'टाइटल रिपोर्ट' },
};

// Listing card (search results, list view) — GEN-API-10: no phone/address
export interface ListingCard {
  id: string;
  title: string;
  pricePaise: Paise;
  area: AreaValue;
  pricePerUnitPaise: Paise;
  type: ListingType;
  purpose: ListingPurpose;
  cityId: string;
  localitySlug: string;
  localityNameEn: string;
  localityNameHi: string;
  verificationLevel: VerificationLevel;
  coverPhotoUrl: string | null;
  postedByType: 'Owner' | 'Agent' | 'Builder';
  postedAt: string; // ISO 8601 UTC
  viewCount: number;
  isFeatured: boolean;
  status: ListingStatus;
}

// Plot-specific fields (LST-R03)
export interface PlotDetails {
  facing?: 'N' | 'S' | 'E' | 'W' | 'NE' | 'NW' | 'SE' | 'SW';
  isCorner: boolean;
  roadWidthFt?: number;
  hasBoundaryWall: boolean;
  approvalAuthority: string;
  pattaType?: string;
  isGatedColony: boolean;
}

// Flat/House-specific fields (LST-R04)
export interface FlatDetails {
  bhk: number;
  bathrooms: number;
  floor: number;
  totalFloors: number;
  furnishing: 'Unfurnished' | 'SemiFurnished' | 'Furnished';
  ageYears?: number;
  isUnderConstruction: boolean;
  possessionDate?: string;
  parkingCount: number;
  carpetAreaSqm?: number;
  builtUpAreaSqm?: number;
}

// Agricultural land fields (LST-R05)
export interface AgriculturalLandDetails {
  khasraNumbers: string[];
  irrigationSource?: string;
  hasRoadAccess: boolean;
  roadAccessWidthFt?: number;
  landUseStatus: 'Agricultural' | 'Converted90A' | 'InProcess';
  tehsil: string;
  village: string;
}
