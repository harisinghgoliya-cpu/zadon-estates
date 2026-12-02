'use client';
import { useState } from 'react';
import { useRouter } from 'next/navigation';
import { authApi } from '@/lib/api';

type Step = 'phone' | 'otp';

export default function LoginPage() {
  const router = useRouter();
  const [step, setStep] = useState<Step>('phone');
  const [phone, setPhone] = useState('');
  const [otp, setOtp] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');

  async function handleSendOtp(e: React.FormEvent) {
    e.preventDefault();
    setError('');
    const cleaned = phone.replace(/\D/g, '');
    if (cleaned.length !== 10) {
      setError('Enter a valid 10-digit mobile number.');
      return;
    }
    setLoading(true);
    try {
      await authApi.sendOtp(`+91${cleaned}`);
      setStep('otp');
    } catch {
      setError('Could not send OTP. Please try again.');
    } finally {
      setLoading(false);
    }
  }

  async function handleVerifyOtp(e: React.FormEvent) {
    e.preventDefault();
    setError('');
    if (otp.length < 4) {
      setError('Enter the OTP sent to your phone.');
      return;
    }
    setLoading(true);
    try {
      const { data } = await authApi.verifyOtp(`+91${phone.replace(/\D/g, '')}`, otp);
      if (data.user.role !== 'Admin') {
        setError('Access denied. Admin account required.');
        return;
      }
      localStorage.setItem('admin_access_token', data.accessToken);
      router.replace('/');
    } catch {
      setError('Invalid OTP. Please try again.');
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="min-h-screen bg-[#0F5F5A] flex items-center justify-center p-4">
      <div className="bg-white rounded-2xl p-8 w-full max-w-sm shadow-2xl">
        {/* Logo / branding */}
        <div className="mb-6 text-center">
          <div className="inline-flex items-center justify-center w-14 h-14 rounded-2xl bg-[#0F5F5A] mb-3">
            <span className="text-white font-bold text-xl">ZE</span>
          </div>
          <h1 className="text-2xl font-bold text-gray-800">Admin Sign In</h1>
          <p className="text-gray-500 text-sm mt-1">Zadon Estates — Staff Portal</p>
        </div>

        {step === 'phone' ? (
          <form onSubmit={handleSendOtp} className="space-y-4">
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Mobile Number
              </label>
              <div className="flex">
                <span className="inline-flex items-center px-3 border border-r-0 border-gray-300 rounded-l-lg bg-gray-50 text-gray-500 text-sm">
                  +91
                </span>
                <input
                  type="tel"
                  inputMode="numeric"
                  maxLength={10}
                  value={phone}
                  onChange={(e) => setPhone(e.target.value)}
                  placeholder="9876543210"
                  className="flex-1 px-3 py-2 border border-gray-300 rounded-r-lg text-sm focus:outline-none focus:ring-2 focus:ring-[#0F5F5A]"
                  required
                />
              </div>
            </div>

            {error && (
              <p className="text-sm text-red-600 bg-red-50 px-3 py-2 rounded-lg">
                {error}
              </p>
            )}

            <button
              type="submit"
              disabled={loading}
              className="w-full bg-[#0F5F5A] text-white py-2.5 rounded-lg font-semibold hover:bg-[#0A4743] disabled:opacity-60 transition-colors"
            >
              {loading ? 'Sending OTP…' : 'Send OTP'}
            </button>
          </form>
        ) : (
          <form onSubmit={handleVerifyOtp} className="space-y-4">
            <p className="text-sm text-gray-600 bg-gray-50 px-3 py-2 rounded-lg">
              OTP sent to <span className="font-medium">+91 {phone}</span>.{' '}
              <button
                type="button"
                onClick={() => { setStep('phone'); setOtp(''); setError(''); }}
                className="text-[#0F5F5A] underline text-xs"
              >
                Change
              </button>
            </p>

            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1">
                Enter OTP
              </label>
              <input
                type="text"
                inputMode="numeric"
                maxLength={6}
                value={otp}
                onChange={(e) => setOtp(e.target.value)}
                placeholder="• • • • • •"
                className="w-full px-3 py-2 border border-gray-300 rounded-lg text-sm text-center tracking-widest text-lg focus:outline-none focus:ring-2 focus:ring-[#0F5F5A]"
                autoFocus
                required
              />
            </div>

            {error && (
              <p className="text-sm text-red-600 bg-red-50 px-3 py-2 rounded-lg">
                {error}
              </p>
            )}

            <button
              type="submit"
              disabled={loading}
              className="w-full bg-[#0F5F5A] text-white py-2.5 rounded-lg font-semibold hover:bg-[#0A4743] disabled:opacity-60 transition-colors"
            >
              {loading ? 'Verifying…' : 'Verify & Sign In'}
            </button>
          </form>
        )}

        <p className="text-xs text-gray-400 mt-6 text-center">
          Authorised staff only. Unauthorised access is logged.
        </p>
      </div>
    </div>
  );
}
