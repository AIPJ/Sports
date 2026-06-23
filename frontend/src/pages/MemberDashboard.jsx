import { Link } from "react-router-dom";
import { BOOKINGS, findGame, findCommunity, COMMUNITIES } from "@/lib/mockData";
import { SportChip } from "@/components/SportIcon";
import { Button } from "@/components/ui/button";
import { Calendar, Clock, MapPin, Trophy, Flame, Heart, ChevronRight } from "lucide-react";
import { Badge } from "@/components/ui/badge";

export default function MemberDashboard() {
  const myBookings = BOOKINGS.filter((b) => b.member === "You");
  const upcoming = myBookings.filter((b) => b.status === "confirmed");
  const favorites = COMMUNITIES.slice(0, 3);

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-10" data-testid="member-dashboard">
      <div className="flex items-center justify-between mb-8">
        <div>
          <p className="text-label mb-3">Welcome back</p>
          <h1 className="font-display text-3xl sm:text-4xl font-semibold tracking-tighter">Hey, Player ⚡</h1>
          <p className="text-sm text-muted-foreground mt-2">You have {upcoming.length} upcoming games this week.</p>
        </div>
        <Link to="/games"><Button data-testid="dash-find-games" className="bg-foreground text-background hover:bg-foreground/90">Find games</Button></Link>
      </div>

      {/* Stats */}
      <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-8">
        <StatCard icon={Calendar} label="Upcoming" value={upcoming.length} accent="text-teal-500" />
        <StatCard icon={Trophy} label="Games played" value="34" accent="text-blue-500" />
        <StatCard icon={Flame} label="Streak" value="7 days" accent="text-amber-500" />
        <StatCard icon={Heart} label="Favorites" value="6" accent="text-rose-500" />
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Upcoming bookings */}
        <section className="lg:col-span-2">
          <div className="flex items-center justify-between mb-4">
            <h2 className="font-display text-xl font-semibold">Upcoming bookings</h2>
            <Link to="/games" data-testid="dash-browse-link" className="text-xs text-muted-foreground hover:text-foreground inline-flex items-center">Browse <ChevronRight className="h-3 w-3" /></Link>
          </div>
          <div className="space-y-3">
            {upcoming.length === 0 && (
              <div className="rounded-lg border border-dashed border-border p-8 text-center text-sm text-muted-foreground">
                No upcoming bookings yet. <Link to="/games" className="text-teal-500 underline">Browse games</Link>
              </div>
            )}
            {upcoming.map((b) => {
              const g = findGame(b.gameId);
              const c = findCommunity(g.communityId);
              return (
                <Link
                  key={b.id}
                  to={`/games/${g.id}/book`}
                  data-testid={`dash-booking-${b.id}`}
                  className="block rounded-lg border border-border bg-card p-5 hover:border-foreground/20 transition-colors"
                >
                  <div className="flex items-start justify-between gap-4">
                    <div className="flex-1 space-y-2">
                      <div className="flex flex-wrap items-center gap-2">
                        <SportChip id={g.sport} />
                        <Badge className="bg-emerald-500/15 text-emerald-600 dark:text-emerald-400 border-emerald-500/30 hover:bg-emerald-500/15">Confirmed</Badge>
                      </div>
                      <h3 className="font-display font-semibold text-lg">{g.title}</h3>
                      <p className="text-xs text-muted-foreground">{c?.name}</p>
                      <div className="flex flex-wrap items-center gap-x-4 gap-y-1 text-xs text-muted-foreground">
                        <span className="inline-flex items-center gap-1"><Calendar className="h-3 w-3" />{new Date(g.date).toDateString()}</span>
                        <span className="inline-flex items-center gap-1"><Clock className="h-3 w-3" />{g.time}</span>
                        <span className="inline-flex items-center gap-1"><MapPin className="h-3 w-3" />{g.venue}</span>
                      </div>
                    </div>
                    <div className="text-right">
                      <p className="font-display text-xl font-semibold">{b.paid === 0 ? "Free" : `₹${b.paid}`}</p>
                      <p className="text-xs text-muted-foreground font-mono">#{b.id}</p>
                    </div>
                  </div>
                </Link>
              );
            })}
          </div>

          {/* Past games */}
          <div className="mt-10">
            <h2 className="font-display text-xl font-semibold mb-4">Activity history</h2>
            <div className="rounded-lg border border-border bg-card p-6">
              <ul className="divide-y divide-border">
                {[
                  { d: "Feb 10", g: "Doubles Social", v: "DLF Tennis Club", s: "Won" },
                  { d: "Feb 06", g: "5-a-Side Friday", v: "TurfXL Koramangala", s: "Played" },
                  { d: "Feb 03", g: "Tuesday Pickup", v: "Bandra Ballers", s: "Played" },
                  { d: "Jan 28", g: "Wednesday Drill", v: "HSR Smashers", s: "Played" },
                ].map((p, i) => (
                  <li key={i} className="py-3 flex items-center justify-between text-sm">
                    <div>
                      <p className="font-medium">{p.g}</p>
                      <p className="text-xs text-muted-foreground">{p.v}</p>
                    </div>
                    <div className="text-right">
                      <p className="font-mono text-xs text-muted-foreground">{p.d}</p>
                      <Badge variant="outline" className="text-xs mt-1">{p.s}</Badge>
                    </div>
                  </li>
                ))}
              </ul>
            </div>
          </div>
        </section>

        {/* Sidebar */}
        <aside className="space-y-6">
          <div className="rounded-lg border border-border bg-card p-6">
            <p className="text-label mb-4">Your favorite communities</p>
            <ul className="space-y-3">
              {favorites.map((c) => (
                <li key={c.id}>
                  <Link to={`/communities/${c.id}`} data-testid={`dash-fav-${c.id}`} className="flex items-center gap-3 group">
                    <img src={c.image} alt="" className="h-10 w-10 rounded-md object-cover" />
                    <div className="flex-1 min-w-0">
                      <p className="text-sm font-medium truncate group-hover:text-teal-500 transition-colors">{c.name}</p>
                      <p className="text-xs text-muted-foreground truncate">{c.location}</p>
                    </div>
                  </Link>
                </li>
              ))}
            </ul>
          </div>
          <div className="rounded-lg border border-border bg-card p-6 space-y-3">
            <p className="text-label">Profile</p>
            <Row k="Phone" v="+91 98765 43210" />
            <Row k="City" v="Mumbai" />
            <Row k="Member since" v="Aug 2024" />
            <Button variant="outline" size="sm" className="w-full mt-2" data-testid="dash-edit-profile">Edit profile</Button>
          </div>
        </aside>
      </div>
    </div>
  );
}

function StatCard({ icon: Icon, label, value, accent }) {
  return (
    <div className="rounded-lg border border-border bg-card p-5">
      <div className="flex items-center justify-between mb-3">
        <p className="text-label">{label}</p>
        <Icon className={`h-4 w-4 ${accent}`} />
      </div>
      <p className="font-display text-3xl font-semibold tracking-tight">{value}</p>
    </div>
  );
}

function Row({ k, v }) {
  return (
    <div className="flex justify-between text-sm">
      <span className="text-muted-foreground">{k}</span>
      <span className="font-medium">{v}</span>
    </div>
  );
}
