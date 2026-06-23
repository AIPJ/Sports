import { Link } from "react-router-dom";
import { GAMES, BOOKINGS, findGame, findCommunity } from "@/lib/mockData";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Plus, Wallet, CalendarCheck, Users, TrendingUp, ArrowUpRight, Clock } from "lucide-react";

export default function AdminDashboard() {
  const today = new Date().toISOString().slice(0, 10);
  const todaysGames = GAMES.slice(0, 3); // mock today's
  const recentBookings = BOOKINGS.slice(0, 5);

  return (
    <div className="p-4 sm:p-6 lg:p-10 space-y-8" data-testid="admin-dashboard">
      <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-4">
        <div>
          <p className="text-label mb-3">Admin Console · Bandra Ballers</p>
          <h1 className="font-display text-3xl sm:text-4xl font-semibold tracking-tighter">Good morning, Rohan 👋</h1>
          <p className="text-sm text-muted-foreground mt-2">Here's what's happening with your community today.</p>
        </div>
        <Link to="/admin/games/new">
          <Button data-testid="admin-create-game-cta" className="bg-foreground text-background hover:bg-foreground/90">
            <Plus className="h-4 w-4" /> Create new game
          </Button>
        </Link>
      </div>

      {/* KPIs */}
      <div className="grid grid-cols-2 lg:grid-cols-4 gap-4">
        <KPI label="Revenue this month" value="₹1,24,800" delta="+22%" icon={Wallet} accent="text-emerald-500" />
        <KPI label="Bookings this week" value="48" delta="+12%" icon={CalendarCheck} accent="text-teal-500" />
        <KPI label="Active members" value="248" delta="+8" icon={Users} accent="text-blue-500" />
        <KPI label="Avg. fill rate" value="91%" delta="+4%" icon={TrendingUp} accent="text-amber-500" />
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Today's games */}
        <section className="lg:col-span-2">
          <div className="flex items-center justify-between mb-4">
            <h2 className="font-display text-xl font-semibold">Today's games</h2>
            <Link to="/admin/bookings" data-testid="admin-view-bookings-link" className="text-xs text-muted-foreground hover:text-foreground inline-flex items-center gap-1">View all <ArrowUpRight className="h-3 w-3" /></Link>
          </div>
          <div className="rounded-lg border border-border bg-card divide-y divide-border">
            {todaysGames.map((g) => {
              const fill = Math.round((g.booked / g.capacity) * 100);
              const c = findCommunity(g.communityId);
              return (
                <div key={g.id} className="p-5 flex items-center gap-4">
                  <div className="h-12 w-12 rounded-md bg-secondary flex items-center justify-center text-xl shrink-0">
                    {g.sport === "basketball" ? "🏀" : g.sport === "football" ? "🏈" : "🎾"}
                  </div>
                  <div className="flex-1 min-w-0">
                    <p className="font-medium truncate">{g.title}</p>
                    <p className="text-xs text-muted-foreground inline-flex items-center gap-1"><Clock className="h-3 w-3" />{g.time} · {g.venue}</p>
                  </div>
                  <div className="text-right shrink-0">
                    <p className="font-display font-semibold">{g.booked}/{g.capacity}</p>
                    <p className="text-xs text-muted-foreground">{fill}% full</p>
                  </div>
                  <Badge variant={fill === 100 ? "default" : "outline"} className="ml-2 hidden sm:inline-flex">
                    {fill === 100 ? "Full" : "Open"}
                  </Badge>
                </div>
              );
            })}
          </div>
        </section>

        {/* Recent bookings */}
        <aside>
          <h2 className="font-display text-xl font-semibold mb-4">Recent activity</h2>
          <ul className="rounded-lg border border-border bg-card divide-y divide-border">
            {recentBookings.map((b) => {
              const g = findGame(b.gameId);
              return (
                <li key={b.id} className="p-4 flex items-center gap-3 text-sm">
                  <div className="h-8 w-8 rounded-full bg-secondary flex items-center justify-center text-xs font-semibold">
                    {b.member[0]}
                  </div>
                  <div className="flex-1 min-w-0">
                    <p className="font-medium truncate">{b.member}</p>
                    <p className="text-xs text-muted-foreground truncate">{g?.title || "—"}</p>
                  </div>
                  <Badge variant="outline" className={
                    b.status === "confirmed" ? "border-emerald-500/30 text-emerald-600 dark:text-emerald-400"
                      : b.status === "waitlist" ? "border-amber-500/30 text-amber-600 dark:text-amber-400"
                      : "border-red-500/30 text-red-500"
                  }>{b.status}</Badge>
                </li>
              );
            })}
          </ul>
        </aside>
      </div>

      {/* Quick actions */}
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

function KPI({ label, value, delta, icon: Icon, accent }) {
  return (
    <div className="rounded-lg border border-border bg-card p-5">
      <div className="flex items-center justify-between mb-3">
        <p className="text-label">{label}</p>
        <Icon className={`h-4 w-4 ${accent}`} />
      </div>
      <p className="font-display text-3xl font-semibold tracking-tight">{value}</p>
      <p className="text-xs text-emerald-500 mt-1">{delta} from last period</p>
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
