'use client';
import Link from 'next/link';
import { usePathname } from 'next/navigation';
import { LayoutDashboard, List, Users, Shield, CheckCircle, CreditCard, Settings, FileText, Map } from 'lucide-react';

const navItems = [
  { href: '/dashboard', label: 'Dashboard', icon: LayoutDashboard },
  { href: '/listings', label: 'Listings', icon: List },
  { href: '/users', label: 'Users', icon: Users },
  { href: '/verification', label: 'Verification Queue', icon: CheckCircle },
  { href: '/kyc', label: 'KYC Review', icon: Shield },
  { href: '/payments', label: 'Payments', icon: CreditCard },
  { href: '/master-data', label: 'Master Data', icon: Map },
  { href: '/audit', label: 'Audit Log', icon: FileText },
  { href: '/settings', label: 'Settings', icon: Settings },
];

export function Sidebar() {
  const pathname = usePathname();
  return (
    <aside className="w-64 bg-sidebar text-sidebar-text flex flex-col">
      <div className="p-4 border-b border-white/10">
        <h1 className="font-bold text-lg">Zadon Estates</h1>
        <p className="text-xs text-white/60">Admin Panel</p>
      </div>
      <nav className="flex-1 p-3 space-y-1">
        {navItems.map(({ href, label, icon: Icon }) => (
          <Link
            key={href}
            href={href}
            className={`flex items-center gap-3 px-3 py-2 rounded-lg text-sm transition-colors ${
              pathname?.startsWith(href) ? 'bg-primary text-white' : 'text-white/70 hover:bg-white/10'
            }`}
          >
            <Icon size={18} />
            {label}
          </Link>
        ))}
      </nav>
    </aside>
  );
}
