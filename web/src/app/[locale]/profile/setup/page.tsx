'use client';
import { useState } from 'react';
import { useTranslations } from 'next-intl';
import { useRouter } from 'next/navigation';
import { useUpdateProfile } from '@/hooks/useAuth';
import { getApiError } from '@/lib/api';

const ROLES = [
  { key: 'Buyer', labelKey: 'auth.role_buyer', descKey: 'auth.role_buyer_desc' },
  { key: 'Owner', labelKey: 'auth.role_owner', descKey: 'auth.role_owner_desc' },
  { key: 'Agent', labelKey: 'auth.role_agent', descKey: 'auth.role_agent_desc' },
  { key: 'Builder', labelKey: 'auth.role_builder', descKey: 'auth.role_builder_desc' },
] as const;

type Role = (typeof ROLES)[number]['key'];

export default function ProfileSetupPage() {
  const t = useTranslations('auth');
  const router = useRouter();
  const [name, setName] = useState('');
  const [language, setLanguage] = useState<'hi' | 'en'>('hi');
  const [role, setRole] = useState<Role | null>(null);
  const [nameError, setNameError] = useState('');
  const [error, setError] = useState('');
  const { mutate: updateProfile, isPending } = useUpdateProfile();

  const validateName = (n: string) => /^[\p{L}\p{M}\s.']{2,60}$/u.test(n.trim());

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    setNameError('');
    setError('');

    if (!validateName(name)) {
      setNameError("Name must be 2–60 characters (letters, spaces, . or ')");
      return;
    }
    if (!role) {
      setError('Please select your role');
      return;
    }

    updateProfile(
      { name: name.trim(), preferredLanguage: language, homeCityId: 'SIKAR_CITY_ID', role, rowVersion: 0 },
      {
        onSuccess: () => router.push('/'),
        onError: (err) => {
          const apiErr = getApiError(err);
          if (apiErr?.code === 'COMMON_CONFLICT_VERSION')
            setError('Profile was updated elsewhere. Please refresh and try again.');
          else setError('Could not save profile. Please try again.');
        },
      }
    );
  };

  return (
    <div className="min-h-screen bg-ze-bg flex items-center justify-center px-4 py-8">
      <div className="w-full max-w-lg">
        <h1 className="text-3xl font-bold text-ze-text mb-1">{t('profile_setup_title')}</h1>
        <p className="text-ze-secondary mb-8">{t('profile_setup_subtitle')}</p>

        <form onSubmit={handleSubmit} className="space-y-6">
          {/* Name */}
          <div className="glass-card-solid p-5">
            <label className="block text-sm font-semibold text-ze-secondary mb-1">
              {t('name_label')}
            </label>
            <input
              type="text"
              value={name}
              onChange={e => {
                setName(e.target.value);
                setNameError('');
              }}
              placeholder={t('name_placeholder')}
              className={`w-full px-4 py-3 rounded-xl border text-ze-text placeholder-ze-secondary/60 outline-none focus:ring-2 focus:ring-primary/30 ${
                nameError ? 'border-red-400' : 'border-gray-200 focus:border-primary'
              }`}
              maxLength={60}
              aria-label={t('name_label')}
              aria-invalid={!!nameError}
            />
            {nameError && (
              <p className="text-red-500 text-sm mt-1" role="alert">
                {nameError}
              </p>
            )}
          </div>

          {/* Language */}
          <div className="glass-card-solid p-5">
            <label className="block text-sm font-semibold text-ze-secondary mb-3">
              {t('language_label')}
            </label>
            <div className="flex gap-3">
              {(['hi', 'en'] as const).map(lang => (
                <button
                  key={lang}
                  type="button"
                  onClick={() => setLanguage(lang)}
                  className={`flex-1 py-3 rounded-xl border-2 font-semibold text-sm transition-all ${
                    language === lang
                      ? 'border-primary bg-primary/10 text-primary'
                      : 'border-gray-200 text-ze-secondary hover:border-primary/40'
                  }`}
                  aria-pressed={language === lang}
                >
                  {lang === 'hi' ? t('language_hindi') : t('language_english')}
                </button>
              ))}
            </div>
          </div>

          {/* Role */}
          <div className="glass-card-solid p-5">
            <label className="block text-sm font-semibold text-ze-secondary mb-3">
              {t('role_label')}
            </label>
            <div className="grid grid-cols-2 gap-3">
              {ROLES.map(r => (
                <button
                  key={r.key}
                  type="button"
                  onClick={() => {
                    setRole(r.key);
                    setError('');
                  }}
                  className={`p-4 rounded-xl border-2 text-left transition-all ${
                    role === r.key
                      ? 'border-primary bg-primary/10'
                      : 'border-gray-200 hover:border-primary/40'
                  }`}
                  aria-pressed={role === r.key}
                >
                  <p
                    className={`font-bold text-sm ${role === r.key ? 'text-primary' : 'text-ze-text'}`}
                  >
                    {t(r.labelKey)}
                  </p>
                  <p
                    className={`text-xs mt-0.5 ${role === r.key ? 'text-primary/80' : 'text-ze-secondary'}`}
                  >
                    {t(r.descKey)}
                  </p>
                </button>
              ))}
            </div>
          </div>

          {error && (
            <p className="text-red-500 text-sm text-center" role="alert">
              {error}
            </p>
          )}

          <button
            type="submit"
            disabled={isPending || !name.trim() || !role}
            className="w-full btn-primary disabled:opacity-40 disabled:cursor-not-allowed"
          >
            {isPending ? t('saving') : t('save_profile')}
          </button>
        </form>
      </div>
    </div>
  );
}
