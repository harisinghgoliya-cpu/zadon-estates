'use client';
import { useQuery } from '@tanstack/react-query';
import { useRouter } from 'next/navigation';
import { dashboardApi, type DashboardStats } from '@/lib/api';
import { LayoutDashboard, Home, ShieldCheck, Users } from 'lucide-react';

interface StatCardProps {
  label: string;
  value: number | undefined;
  icon: React.ReactNode;
  color: string;
  href: string;
  loading: boolean;
}

function StatCard({ label, value, icon, color, href, loading }: StatCardProps) {
  const router = useRouter();
  return (
    <button
      onClick={() => router.push(href)}
      className={`rounded-2xl p-6 border flex flex-col gap-3 text-left transition-all hover:shadow-md hover:-translate-y-0.5 ${color}`}
    >
      <div className="flex items-center justify-between">
        <div className="opacity-70">{icon}</div>
      </div>
      {loading ? (
        <div className="h-10 w-20 rounded-lg bg-current opacity-10 animate-pulse" />
      ) : (
        <p className="text-4xl font-bold">{value?.toLocaleString('en-IN') ?? '—'}</p>
      )}
      <p className="text-sm font-medium opacity-70">{label}</p>
    </button>
  );
}

export default function DashboardPage() {
  const { data, isLoading, error } = useQuery<DashboardStats>({
    queryKey: ['dashboard-stats'],
    queryFn: () => dashboardApi.getStats().then((r) => r.data),
    refetchInterval: 60_000,
  });

  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-2xl font-bold text-gray-800">Dashboard</h2>
        <p className="text-gray-500 text-sm mt-1">Real-time overview · auto-refreshes every minute</p>
      </div>

      {error && (
        <div className="bg-red-50 border border-red-200 text-red-700 text-sm px-4 py-3 rounded-xl">
          Could not load stats. The API may be starting up — will retry automatically.
        </div>
      )}

      <div className="grid grid-cols-2 xl:grid-cols-4 gap-4">
        <StatCard
          label="Pending Listings"
          value={data?.pendingListings}
          loading={isLoading}
          icon={<Home size={24} />}
          color="bg-orange-50 text-orange-700 border-orange-100"
          href="/listings"
        />
        <StatCard
          label="Pending KYC"
          value={data?.pendingKyc}
          loading={isLoading}
          icon={<ShieldCheck size={24} />}
          color="bg-yellow-50 text-yellow-700 border-yellow-100"
          href="/kyc"
        />
        <StatCard
          label="Active Listings"
          value={data?.activeListings}
          loading={isLoading}
          icon={<LayoutDashboard size={24} />}
          color="bg-teal-50 text-teal-700 border-teal-100"
          href="/listings"
        />
        <StatCard
          label="Total Users"
          value={data?.totalUsers}
          loading={isLoading}
          icon={<Users size={24} />}
          color="bg-blue-50 text-blue-700 border-blue-100"
          href="/users"
        />
      </div>
    </div>
  );
}
