import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { communitiesApi } from "@/lib/api/communities";
import { useAuth } from "@/context/AuthContext";
import { Button } from "@/components/ui/button";
import { Building2, Users, Wallet, ClipboardCheck, Plus, ArrowUpRight } from "lucide-react";

export default function SuperAdminDashboard() {
  const { user } = useAuth();
  const [stats, setStats] = useState({ communities: 0, members: 0 });

  useEffect(() => {
    communitiesApi.list({ pageSize: 100 }).then((data) => {
      const items = data.items || [];
      setStats({
        communities: data.totalCount ?? items.length,
        members: items.reduce((sum, c) => sum + (c.memberCount || 0), 0),
      });
    }).catch(() => {});
  }, []);

  return (
    <div className="p-4 sm:p-6 lg:p-10 space-y-8" data-testid="super-admin-dashboard">
      <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-4">
        <div>
          <p className="text-label mb-3">Platform Master Console</p>
          <h1 className="font-display text-3xl sm:text-4xl font-semibold tracking-tighter">
            Hello, {user?.fullName?.split(" ")[0] || "Admin"} 👋
          </h1>
          <p className="text-sm text-muted-foreground mt-2">Manage all communities, collections, and attendance across PlayDistrict.</p>
        </div>
        <Link to="/platform/communities?create=1">
          <Button className="bg-foreground text-background hover:bg-foreground/90">
            <Plus className="h-4 w-4" /> Create community
          </Button>
        </Link>
      </div>

      <div className="grid grid-cols-2 lg:grid-cols-4 gap-4">
        <StatCard icon={Building2} label="Communities" value={stats.communities} accent="text-teal-500" />
        <StatCard icon={Users} label="Total members" value={stats.members} accent="text-blue-500" />
        <StatCard icon={Wallet} label="Collections" value="—" accent="text-emerald-500" hint="View payments" to="/platform/collections" />
        <StatCard icon={ClipboardCheck} label="Attendance" value="—" accent="text-amber-500" hint="View reports" to="/platform/attendance" />
      </div>

      <section>
        <div className="flex items-center justify-between mb-4">
          <h2 className="font-display text-xl font-semibold">Quick links</h2>
        </div>
        <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
          <QuickLink to="/platform/communities" title="All communities" desc="Create, edit, and inspect every community" />
          <QuickLink to="/platform/collections" title="Collections" desc="Platform-wide payment & revenue overview" />
          <QuickLink to="/platform/attendance" title="Attendance" desc="Cross-community attendance & fill rates" />
        </div>
      </section>
    </div>
  );
}

function StatCard({ icon: Icon, label, value, accent, hint, to }) {
  const inner = (
    <div className="rounded-lg border border-border bg-card p-5">
      <div className="flex items-center justify-between mb-3">
        <p className="text-label">{label}</p>
        <Icon className={`h-4 w-4 ${accent}`} />
      </div>
      <p className="font-display text-3xl font-semibold tracking-tight">{value}</p>
      {hint && <p className="text-xs text-muted-foreground mt-1">{hint}</p>}
    </div>
  );
  return to ? <Link to={to}>{inner}</Link> : inner;
}

function QuickLink({ to, title, desc }) {
  return (
    <Link to={to} className="rounded-lg border border-border bg-card p-5 hover:bg-secondary/30 transition-colors group">
      <div className="flex items-start justify-between">
        <div>
          <h3 className="font-display font-semibold mb-1">{title}</h3>
          <p className="text-xs text-muted-foreground">{desc}</p>
        </div>
        <ArrowUpRight className="h-4 w-4 text-muted-foreground group-hover:text-teal-500" />
      </div>
    </Link>
  );
}
