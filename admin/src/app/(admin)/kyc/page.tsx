import { ShieldCheck } from 'lucide-react';

export default function KycPage() {
  return (
    <div className="space-y-4">
      <div>
        <h2 className="text-2xl font-bold text-gray-800">KYC Reviews</h2>
        <p className="text-gray-500 text-sm mt-1">Agent and seller identity verification</p>
      </div>

      <div className="bg-white rounded-xl border border-gray-200 flex flex-col items-center justify-center py-24 text-center px-4">
        <ShieldCheck size={48} className="text-[#0F5F5A] opacity-30 mb-4" />
        <h3 className="text-lg font-semibold text-gray-700">KYC Review coming soon</h3>
        <p className="text-gray-500 text-sm mt-2 max-w-xs">
          KYC admin endpoints are being built. This section will allow reviewing
          agent and seller identity documents.
        </p>
      </div>
    </div>
  );
}
