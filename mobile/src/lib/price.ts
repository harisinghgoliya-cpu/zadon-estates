/** Convert paise to display string (₹ X Lakh / Cr) */
export function formatPrice(paise: number): string {
  const rupees = paise / 100;
  if (rupees >= 1_00_00_000) return `₹${(rupees / 1_00_00_000).toFixed(1)} Cr`;
  if (rupees >= 1_00_000) return `₹${(rupees / 1_00_000).toFixed(1)} L`;
  return `₹${rupees.toLocaleString('en-IN')}`;
}

/** User enters rupees → paise */
export function rupeesToPaise(rupees: number): number {
  return Math.round(rupees * 100);
}
