import { NextIntlClientProvider } from 'next-intl';
import { getMessages } from 'next-intl/server';
import { notFound } from 'next/navigation';
import { routing } from '@/i18n/routing';
import type { Metadata } from 'next';
import { Inter, Noto_Sans, Noto_Sans_Devanagari } from 'next/font/google';
import '../globals.css';
import { Navbar } from '@/components/nav/Navbar';
import { QueryProvider } from '@/providers/QueryProvider';

const inter = Inter({ subsets: ['latin'], variable: '--font-inter', display: 'swap' });
const notoSans = Noto_Sans({
  subsets: ['latin'],
  weight: ['400', '500', '600'],
  variable: '--font-noto-sans',
  display: 'swap',
});
const notoDevanagari = Noto_Sans_Devanagari({
  subsets: ['devanagari'],
  weight: ['400', '500', '600', '700'],
  variable: '--font-devanagari',
  display: 'swap',
});

export const metadata: Metadata = {
  title: 'Zadon Estates — Verified Properties in Sikar',
  description:
    'Find verified plots, flats, houses and land in Sikar, Rajasthan. Patta, registry and site verification included.',
  keywords: ['real estate Sikar', 'plots Sikar', 'property Rajasthan', 'सीकर प्लॉट', 'सीकर मकान'],
  openGraph: {
    title: 'Zadon Estates — Verified Properties in Sikar',
    description: 'Find verified plots, flats, houses and land in Sikar, Rajasthan.',
    type: 'website',
    locale: 'hi_IN',
    alternateLocale: 'en_IN',
  },
};

export function generateStaticParams() {
  return routing.locales.map((locale) => ({ locale }));
}

export default async function LocaleLayout({
  children,
  params,
}: {
  children: React.ReactNode;
  params: Promise<{ locale: string }>;
}) {
  const { locale } = await params;

  if (!routing.locales.includes(locale as 'en' | 'hi')) {
    notFound();
  }

  const messages = await getMessages();

  return (
    <html
      lang={locale}
      className={`${inter.variable} ${notoSans.variable} ${notoDevanagari.variable}`}
    >
      <body className="min-h-screen bg-ze-bg font-sans antialiased">
        <NextIntlClientProvider messages={messages}>
          <QueryProvider>
            <Navbar />
            <main>{children}</main>
          </QueryProvider>
        </NextIntlClientProvider>
      </body>
    </html>
  );
}
