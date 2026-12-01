import { clsx, type ClassValue } from 'clsx';
import { twMerge } from 'tailwind-merge';

/** Merge Tailwind classes safely (clsx + tailwind-merge). */
export function cn(...inputs: ClassValue[]): string {
  return twMerge(clsx(inputs));
}

/** Format paise as Indian currency string (e.g. ₹25 L, ₹1.2 Cr). */
export function formatPrice(paise: number): string {
  const r = paise / 100;
  if (r >= 10_000_000) return `₹${(r / 10_000_000).toFixed(1)} Cr`;
  if (r >= 100_000) return `₹${(r / 100_000).toFixed(0)} L`;
  return `₹${r.toLocaleString('en-IN')}`;
}
