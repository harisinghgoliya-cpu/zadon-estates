import type { Config } from 'tailwindcss';

const config: Config = {
  content: ['./src/**/*.{js,ts,jsx,tsx,mdx}'],
  theme: {
    extend: {
      colors: {
        primary: { DEFAULT: '#0F5F5A', pressed: '#0A4743' },
        accent: { DEFAULT: '#E8913A', text: '#8A4B0F' },
        ze: {
          bg: '#F3ECE2',
          text: '#1B1F23',
          secondary: '#3E4A54',
          'glow-saffron': '#F2A65A',
          'glow-teal': '#2C8C84',
          'glow-sand': '#E9C9A0',
          glass: 'rgba(255,255,255,0.58)',
        },
      },
      fontFamily: {
        sans: ['var(--font-inter)', 'var(--font-noto-sans)', 'Inter', 'Noto Sans', 'sans-serif'],
        hindi: ['var(--font-devanagari)', 'Noto Sans Devanagari', 'sans-serif'],
      },
      borderRadius: {
        card: '20px',
        sheet: '28px',
      },
      backdropBlur: { glass: '24px' },
    },
  },
  plugins: [],
};

export default config;
