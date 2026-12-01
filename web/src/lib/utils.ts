import { clsx, type ClassValue } from 'clsx';
import { twMerge } from 'tailwind-merge';

/** Merge Tailwind classes safely (clsx + tailwind-merge). */
export function cn(...inputs: ClassValue[]): string {
  return twMerge(clsx(inputs));
}

/** Format paise as Indian currency string (e.g. ₹25 L, ₹1.2 Cr). */
export { formatPrice } from '@/lib/price';
