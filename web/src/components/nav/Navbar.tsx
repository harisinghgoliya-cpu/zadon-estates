'use client';

import Link from 'next/link';
import { useTranslations, useLocale } from 'next-intl';
import { usePathname } from 'next/navigation';
import { Home, Search, PlusSquare, LogIn, Menu, X } from 'lucide-react';
import { useState } from 'react';

export function Navbar() {
  const t = useTranslations('nav');
  const locale = useLocale();
  const pathname = usePathname();
  const [mobileOpen, setMobileOpen] = useState(false);

  // Switch locale but stay on the SAME page (swap the leading /hi or /en segment).
  const otherLocale = locale === 'hi' ? 'en' : 'hi';
  const switchLocaleHref = (() => {
    const rest = (pathname ?? `/${locale}`).replace(/^\/(hi|en)(?=\/|$)/, '');
    return `/${otherLocale}${rest}` || `/${otherLocale}`;
  })();

  const links = [
    { href: `/${locale}`, label: t('home'), icon: Home },
    { href: `/${locale}/search`, label: t('search'), icon: Search },
    { href: `/${locale}/post`, label: t('post'), icon: PlusSquare },
  ];

  return (
    <header className="sticky top-0 z-50 glass-card-solid border-b border-white/40 px-4 py-3">
      <div className="max-w-6xl mx-auto flex items-center justify-between">
        {/* Logo */}
        <Link href={`/${locale}`} className="flex items-center gap-2">
          <span className="text-primary font-bold text-xl tracking-tight">Zadon Estates</span>
          <span className="text-accent text-xs font-semibold uppercase tracking-widest hidden sm:block">
            Sikar
          </span>
        </Link>

        {/* Desktop nav */}
        <nav className="hidden md:flex items-center gap-6">
          {links.map(({ href, label }) => (
            <Link
              key={href}
              href={href}
              className="text-ze-secondary hover:text-primary font-medium transition-colors text-sm"
            >
              {label}
            </Link>
          ))}
        </nav>

        {/* Desktop actions */}
        <div className="hidden md:flex items-center gap-3">
          {/* Language toggle */}
          <Link
            href={switchLocaleHref}
            className="text-xs font-semibold text-ze-secondary hover:text-primary border border-ze-secondary/30 px-3 py-1.5 rounded-full transition-colors"
          >
            {locale === 'hi' ? 'English' : 'हिंदी'}
          </Link>
          <Link href={`/${locale}/sign-in`} className="btn-primary text-sm py-2 px-4">
            {t('login')}
          </Link>
        </div>

        {/* Mobile hamburger */}
        <button
          className="md:hidden p-2 text-ze-secondary"
          onClick={() => setMobileOpen((o) => !o)}
          aria-label="Toggle menu"
        >
          {mobileOpen ? <X size={22} /> : <Menu size={22} />}
        </button>
      </div>

      {/* Mobile menu */}
      {mobileOpen && (
        <div className="md:hidden mt-2 pb-3 border-t border-white/40">
          <nav className="flex flex-col gap-1 mt-2">
            {links.map(({ href, label, icon: Icon }) => (
              <Link
                key={href}
                href={href}
                className="flex items-center gap-3 px-4 py-3 text-ze-secondary hover:text-primary hover:bg-primary/5 rounded-xl transition-colors"
                onClick={() => setMobileOpen(false)}
              >
                <Icon size={18} />
                <span className="font-medium">{label}</span>
              </Link>
            ))}
            <div className="flex items-center gap-3 px-4 mt-2">
              <Link
                href={switchLocaleHref}
                className="text-xs font-semibold text-ze-secondary border border-ze-secondary/30 px-3 py-1.5 rounded-full"
                onClick={() => setMobileOpen(false)}
              >
                {locale === 'hi' ? 'English' : 'हिंदी'}
              </Link>
              <Link
                href={`/${locale}/sign-in`}
                className="btn-primary text-sm py-2 px-4"
                onClick={() => setMobileOpen(false)}
              >
                <LogIn size={16} className="inline mr-1" />
                {t('login')}
              </Link>
            </div>
          </nav>
        </div>
      )}
    </header>
  );
}
