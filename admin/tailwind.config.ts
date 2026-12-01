import type { Config } from 'tailwindcss';
const config: Config = {
  content: ['./src/**/*.{js,ts,jsx,tsx,mdx}'],
  theme: {
    extend: {
      colors: {
        primary: '#0F5F5A',
        accent: '#E8913A',
        sidebar: '#1B2A2A',
        'sidebar-text': '#E8F4F3',
      },
    },
  },
  plugins: [],
};
export default config;
