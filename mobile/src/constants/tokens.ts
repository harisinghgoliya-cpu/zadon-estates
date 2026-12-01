export const Colors = {
  primary: '#0F5F5A',
  primaryPressed: '#0A4743',
  accent: '#E8913A',
  accentText: '#8A4B0F',
  background: '#F3ECE2',
  textPrimary: '#1B1F23',
  textSecondary: '#3E4A54',
  glowSaffron: '#F2A65A',
  glowTeal: '#2C8C84',
  glowSand: '#E9C9A0',
  white: '#FFFFFF',
  glass: 'rgba(255,255,255,0.58)',
  border: 'rgba(255,255,255,0.4)',
  error: '#D32F2F',
  success: '#2E7D32',
} as const;

export const Typography = {
  fontFamily: {
    regular: 'NotoSans_400Regular',
    medium: 'NotoSans_500Medium',
    bold: 'NotoSans_700Bold',
  },
  fontSize: { xs: 12, sm: 14, base: 16, lg: 20, xl: 28, xxl: 34 },
  lineHeight: { tight: 1.2, normal: 1.5, relaxed: 1.75 },
} as const;

export const Spacing = {
  xs: 4, sm: 8, md: 16, lg: 24, xl: 32, xxl: 48,
} as const;

export const Radius = {
  card: 20, sheet: 28, pill: 999, sm: 8, md: 12,
} as const;
