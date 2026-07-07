import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { useAuth } from "@/context/AuthContext";
import { adminEventsApi } from "@/lib/api/adminEvents";
import { adminCommunityApi } from "@/lib/api/adminCommunity";
import { mapAdminEventToRow } from "@/lib/mappers";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Plus, Wallet, CalendarCheck, Users, TrendingUp, ArrowUpRight, Clock } from "lucide-react";

export default function AdminDashboard() {
  const { user } = useAuth();
  const [community, setCommunity] = useState(null);
  const [games, setGames] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    Promise.all([
      adminCommunityApi.getMyCommunity().catch(() => null),
      adminEventsApi.list({ pageSize: 50 }).catch(() => []),
    ])
      .then(([c, events]) => {
        setCommunity(c);
        setGames((events || []).map(mapAdminEventToRow));
      })
      .finally(() => setLoading(false));
  }, []);

  const today = new Date().toISOString().slice(0, 10);
  const todaysGames = games.filter((g) => g.date === today).slice(0, 5);
  const totalBooked = games.reduce((sum, g) => sum + g.booked, 0);
  const totalCapacity = games.reduce((sum, g) => sum + g.capacity, 0);
  const fillRate = totalCapacity > 0 ? Math.round((totalBooked / totalCapacity) * 100) : 0;

  return (
    <div className="p-4 sm:p-6 lg:p-10 space-y-8" data-testid="admin-dashboard">
      <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-4">
        <div>
          <p className="text-label mb-3">Admin Console{community?.communityName ? ` · ${community.communityName}` : ""}</p>
          <h1 className="font-display text-3xl sm:text-4xl font-semibold tracking-tighter">
            Good morning, {user?.fullName?.split(" ")[0] || "Admin"} 👋
          </h1>
          <p className="text-sm text-muted-foreground mt-2">Here&apos;s what&apos;s happening with your community today.</p>
        </div>
        <Link to="/admin/games/new">
          <Button data-testid="admin-create-game-cta" className="bg-foreground text-background hover:bg-foreground/90">
            <Plus className="h-4 w-4" /> Create new game
          </Button>
        </Link>
      </div>

      <div className="grid grid-cols-2 lg:grid-cols-4 gap-4">
        <KPI label="Your games" value={loading ? "—" : String(games.length)} icon={CalendarCheck} accent="text-teal-500" />
        <KPI label="Total slots booked" value={loading ? "—" : String(totalBooked)} icon={Users} accent="text-blue-500" />
        <KPI label="Avg. fill rate" value={loading ? "—" : `${fillRate}%`} icon={TrendingUp} accent="text-amber-500" />
        <KPI label="Revenue" value="—" icon={Wallet} accent="text-emerald-500" hint="Analytics coming soon" />
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <section className="lg:col-span-2">
          <div className="flex items-center justify-between mb-4">
            <h2 className="font-display text-xl font-semibold">Today&apos;s games</h2>
            <Link to="/admin/bookings" data-testid="admin-view-bookings-link" className="text-xs text-muted-foreground hover:text-foreground inline-flex items-center gap-1">
              View bookings <ArrowUpRight className="h-3 w-3" />
            </Link>
          </div>
          <div className="rounded-lg border border-border bg-card divide-y divide-border">
            {loading ? (
              <p className="p-5 text-sm text-muted-foreground">Loading games...</p>
            ) : todaysGames.length === 0 ? (
              <p className="p-5 text-sm text-muted-foreground">No games scheduled for today. Create one to get started.</p>
            ) : (
              todaysGames.map((g) => {
                const fill = g.capacity > 0 ? Math.round((g.booked / g.capacity) * 100) : 0;
                return (
                  <Link key={g.id} to={`/admin/games/${g.id}/manage`} className="p-5 flex items-center gap-4 hover:bg-secondary/30 transition-colors">
                    <div className="flex-1 min-w-0">
                      <p className="font-medium truncate">{g.title}</p>
                      <p className="text-xs text-muted-foreground inline-flex items-center gap-1">
                        <Clock className="h-3 w-3" />{g.time} · {g.venue}
                      </p>
                    </div>
                    <div className="text-right shrink-0">
                      <p className="font-display font-semibold">{g.booked}/{g.capacity}</p>
                      <p className="text-xs text-muted-foreground">{fill}% full</p>
                    </div>
                    <Badge variant={fill === 100 ? "default" : "outline"} className="ml-2 hidden sm:inline-flex">
                      {fill === 100 ? "Full" : "Open"}
                    </Badge>
                  </Link>
                );
              })
            )}
          </div>
        </section>

        <aside>
          <h2 className="font-display text-xl font-semibold mb-4">Upcoming games</h2>
          <ul className="rounded-lg border border-border bg-card divide-y divide-border">
            {loading ? (
              <li className="p-4 text-sm text-muted-foreground">Loading...</li>
            ) : games.length === 0 ? (
              <li className="p-4 text-sm text-muted-foreground">No games yet. Create your first game to get started.</li>
            ) : (
              games.slice(0, 5).map((g) => (
                <li key={g.id}>
                  <Link to={`/admin/games/${g.id}/manage`} className="block p-4 text-sm hover:bg-secondary/30 transition-colors">
                    <p className="font-medium truncate">{g.title}</p>
                    <p className="text-xs text-muted-foreground">{g.date} · {g.time}</p>
                  </Link>
                </li>
              ))
            )}
          </ul>
        </aside>
      </div>

      <section>
        <h2 className="font-display text-xl font-semibold mb-4">Quick actions</h2>
        <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
          <QuickAction to="/admin/games/new" title="Create game" desc="Schedule a new game in 60 seconds" testid="qa-create-game" />
          <QuickAction to="/admin/bookings" title="Manage bookings" desc="See attendees, refunds, waitlists" testid="qa-bookings" />
          <QuickAction to="/admin/analytics" title="Open analytics" desc="Revenue, attendance, popular sports" testid="qa-analytics" />
        </div>
      </section>
    </div>
  );
}

function KPI({ label, value, icon: Icon, accent, hint }) {
  return (
    <div className="rounded-lg border border-border bg-card p-5">
      <div className="flex items-center justify-between mb-3">
        <p className="text-label">{label}</p>
        <Icon className={`h-4 w-4 ${accent}`} />
      </div>
      <p className="font-display text-3xl font-semibold tracking-tight">{value}</p>
      {hint && <p className="text-xs text-muted-foreground mt-1">{hint}</p>}
    </div>
  );
}

function QuickAction({ to, title, desc, testid }) {
  return (
    <Link to={to} data-testid={testid} className="rounded-lg border border-border bg-card p-5 hover:bg-secondary/30 transition-colors group">
      <div className="flex items-start justify-between">
        <div>
          <h3 className="font-display font-semibold mb-1">{title}</h3>
          <p className="text-xs text-muted-foreground">{desc}</p>
        </div>
        <ArrowUpRight className="h-4 w-4 text-muted-foreground group-hover:text-teal-500 transition-colors" />
      </div>
    </Link>
  );
}
