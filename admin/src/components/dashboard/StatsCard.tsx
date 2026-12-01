interface StatsCardProps { title: string; value: string; change: string; color: string; }
export function StatsCard({ title, value, change, color }: StatsCardProps) {
  const colorMap: Record<string, string> = {
    primary: 'bg-teal-50 text-teal-700',
    orange: 'bg-orange-50 text-orange-700',
    teal: 'bg-cyan-50 text-cyan-700',
    green: 'bg-green-50 text-green-700',
  };
  return (
    <div className={`rounded-xl p-5 border ${colorMap[color] || 'bg-gray-50 text-gray-700'} border-current border-opacity-20`}>
      <p className="text-sm font-medium opacity-70">{title}</p>
      <p className="text-3xl font-bold mt-1">{value}</p>
      <p className="text-xs mt-1 opacity-60">{change}</p>
    </div>
  );
}
