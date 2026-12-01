export function RecentActivity() {
  const activities = [
    { action: 'Listing approved', detail: 'Plot in Piprali Road', time: '2 min ago', type: 'success' },
    { action: 'KYC submitted', detail: 'New agent registration', time: '15 min ago', type: 'info' },
    { action: 'Fraud flag raised', detail: 'Score 65 on listing #1234', time: '1 hr ago', type: 'warning' },
    { action: 'Listing rejected', detail: 'Duplicate detected', time: '2 hr ago', type: 'error' },
  ];
  const typeColors: Record<string, string> = {
    success: 'bg-green-100 text-green-700',
    info: 'bg-blue-100 text-blue-700',
    warning: 'bg-orange-100 text-orange-700',
    error: 'bg-red-100 text-red-700',
  };
  return (
    <div className="bg-white rounded-xl p-6 border border-gray-200">
      <h3 className="font-semibold text-gray-700 mb-4">Recent Activity</h3>
      <ul className="space-y-3">
        {activities.map((a, i) => (
          <li key={i} className="flex items-start gap-3">
            <span className={`text-xs px-2 py-1 rounded-full font-medium flex-shrink-0 ${typeColors[a.type]}`}>{a.type}</span>
            <div className="flex-1">
              <p className="text-sm font-medium text-gray-700">{a.action}</p>
              <p className="text-xs text-gray-500">{a.detail} · {a.time}</p>
            </div>
          </li>
        ))}
      </ul>
    </div>
  );
}
