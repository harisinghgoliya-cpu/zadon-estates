import { useTranslations } from 'next-intl';
import { MapPin, Camera, IndianRupee, FileText } from 'lucide-react';
import type { Metadata } from 'next';

export const metadata: Metadata = {
  title: 'Post Property — Zadon Estates',
  description: 'List your property for free on Zadon Estates. Reach verified buyers in Sikar.',
};

const STEPS = [
  { key: 'step1', icon: FileText },
  { key: 'step2', icon: MapPin },
  { key: 'step3', icon: Camera },
  { key: 'step4', icon: IndianRupee },
] as const;

export default function PostPropertyPage() {
  const t = useTranslations('post');

  return (
    <div className="min-h-screen bg-ze-bg py-8 px-4">
      <div className="max-w-2xl mx-auto">
        {/* Header */}
        <div className="text-center mb-8">
          <h1 className="text-2xl sm:text-3xl font-bold text-ze-text">{t('title')}</h1>
          <p className="text-ze-secondary mt-2">{t('subtitle')}</p>
        </div>

        {/* Step indicator */}
        <div className="flex items-center justify-between mb-8">
          {STEPS.map(({ key, icon: Icon }, idx) => (
            <div key={key} className="flex items-center flex-1">
              <div className="flex flex-col items-center gap-1.5 flex-1">
                <div
                  className={`w-10 h-10 rounded-full flex items-center justify-center font-bold text-sm transition-colors ${
                    idx === 0
                      ? 'bg-primary text-white'
                      : 'bg-white/70 border-2 border-ze-secondary/20 text-ze-secondary'
                  }`}
                >
                  <Icon size={16} />
                </div>
                <span className="text-xs text-ze-secondary text-center hidden sm:block leading-tight">
                  {t(key)}
                </span>
              </div>
              {idx < STEPS.length - 1 && (
                <div className="h-px flex-1 bg-ze-secondary/20 mx-1" />
              )}
            </div>
          ))}
        </div>

        {/* Step 1 form — Sprint 0 scaffold */}
        <div className="glass-card-solid p-6 space-y-5">
          <h2 className="font-semibold text-ze-text text-lg">{t('step1')}</h2>

          {/* Property type */}
          <div>
            <label className="block text-sm font-medium text-ze-secondary mb-2">
              Property Type
            </label>
            <div className="grid grid-cols-2 sm:grid-cols-4 gap-2">
              {['Plot', 'Flat', 'House', 'Land'].map((type) => (
                <button
                  key={type}
                  className="py-2.5 px-3 rounded-xl border-2 border-ze-secondary/20 text-ze-secondary text-sm font-medium hover:border-primary hover:text-primary transition-colors"
                >
                  {type}
                </button>
              ))}
            </div>
          </div>

          {/* Title */}
          <div>
            <label className="block text-sm font-medium text-ze-secondary mb-2">
              Property Title
            </label>
            <input
              type="text"
              placeholder="e.g. 100 Sq Yd Plot near RIICO"
              className="w-full px-4 py-3 glass-card-solid outline-none text-ze-text placeholder-ze-secondary/60 focus:ring-2 focus:ring-primary/30 transition-shadow"
            />
          </div>

          {/* Area */}
          <div className="grid grid-cols-2 gap-3">
            <div>
              <label className="block text-sm font-medium text-ze-secondary mb-2">Area</label>
              <input
                type="number"
                placeholder="100"
                className="w-full px-4 py-3 glass-card-solid outline-none text-ze-text placeholder-ze-secondary/60 focus:ring-2 focus:ring-primary/30 transition-shadow"
              />
            </div>
            <div>
              <label className="block text-sm font-medium text-ze-secondary mb-2">Unit</label>
              <select className="w-full px-4 py-3 glass-card-solid outline-none text-ze-text focus:ring-2 focus:ring-primary/30 transition-shadow bg-transparent">
                <option>Sq Yd</option>
                <option>Sq Ft</option>
                <option>Sq Mt</option>
                <option>Bigha</option>
                <option>Biswa</option>
                <option>Acre</option>
              </select>
            </div>
          </div>

          {/* Sprint 0 note */}
          <p className="text-xs text-ze-secondary bg-primary/5 rounded-xl p-3">
            Sprint 0 scaffold — form submission and API integration planned for Sprint 1.
          </p>

          <button className="btn-primary w-full" disabled>
            Next →
          </button>
        </div>
      </div>
    </div>
  );
}
