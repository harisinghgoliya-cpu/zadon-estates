import { StatsCard } from '@/components/dashboard/StatsCard';
import { RecentActivity } from '@/components/dashboard/RecentActivity';

export default function DashboardPage() {
  return (
    <div className="space-y-6">
      <h2 className="text-2xl font-bold text-gray-800">Dashboard</h2>
      <div className="grid grid-cols-4 gap-4">
        <StatsCard title="Live Listings" value="1,247" change="+12 today" color="primary" />
        <StatsCard title="Pending Review" value="23" change="SLA: 2 critical" color="orange" />
        <StatsCard title="New Users (7d)" value="156" change="+34%" color="teal" />
        <StatsCard title="Revenue (MTD)" value="₹1.2L" change="+8%" color="green" />
      </div>
      <div className="grid grid-cols-2 gap-6">
        <RecentActivity />
        <div className="bg-white rounded-xl p-6 border border-gray-200">
          <h3 className="font-semibold text-gray-700 mb-4">Verification Queue</h3>
          <p className="text-gray-500 text-sm">3 L2 tasks · 1 L3 task pending</p>
        </div>
      </div>
    </div>
  );
}
