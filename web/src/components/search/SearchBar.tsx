'use client';

import { useState } from 'react';
import { useRouter } from 'next/navigation';
import { useLocale } from 'next-intl';
import { Search } from 'lucide-react';

interface SearchBarProps {
  placeholder: string;
  buttonText: string;
}

export function SearchBar({ placeholder, buttonText }: SearchBarProps) {
  const [query, setQuery] = useState('');
  const router = useRouter();
  const locale = useLocale();

  const handleSearch = () => {
    const destination = query.trim()
      ? `/${locale}/search?q=${encodeURIComponent(query.trim())}`
      : `/${locale}/search`;
    router.push(destination);
  };

  return (
    <div className="flex gap-2 max-w-xl mx-auto w-full">
      <div className="flex-1 relative">
        <Search
          size={18}
          className="absolute left-4 top-1/2 -translate-y-1/2 text-ze-secondary pointer-events-none"
        />
        <input
          type="text"
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          onKeyDown={(e) => e.key === 'Enter' && handleSearch()}
          placeholder={placeholder}
          className="w-full pl-11 pr-4 py-3 glass-card-solid outline-none text-ze-text placeholder-ze-secondary/70 focus:ring-2 focus:ring-primary/30 transition-shadow text-base"
        />
      </div>
      <button onClick={handleSearch} className="btn-primary whitespace-nowrap">
        {buttonText}
      </button>
    </div>
  );
}
