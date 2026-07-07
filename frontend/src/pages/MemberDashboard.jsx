import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { memberProfileApi } from "@/lib/api/memberProfile";
import { bookingsApi } from "@/lib/api/bookings";
import { communitiesApi } from "@/lib/api/communities";
import { mapBookingToCard, mapCommunityToCard } from "@/lib/mappers";
import { SportChip } from "@/components/SportIcon";
import { Button } from "@/components/ui/button";
import { Calendar, Clock, MapPin, Trophy, Heart, ChevronRight, UserCircle } from "lucide-react";
import { Badge } from "@/components/ui/badge";

export default function MemberDashboard() {
  const [profile, setProfile] = useState(null);
  const [bookings, setBookings] = useState([]);
  const [communities, setCommunities] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    Promise.all([
      memberProfileApi.getMyProfile(),
      bookingsApi.getMine(1, 50).catch(() => []),
      communitiesApi.list({ pageSize: 6 }).catch(() => ({ items: [] })),
    ])
      .then(([p, b, c]) => {
        setProfile(p);
        setBookings((b || []).map(mapBookingToCard));
        setCommunities((c.items || []).slice(0, 3).map(mapCommunityToCard));
      })
      .finally(() => setLoading(false));
  }, []);

  const displayName = profile?.displayName?.trim() || "Player";
  const upcoming = bookings.filter((b) => b.status === "confirmed" || b.status === "pending");
  const past = bookings.filter((b) => b.status === "cancelled" || b.status === "completed");

  return (
    <div data-testid="member-dashboard">
      <div className="flex items-center justify-between mb-8">
        <div>
          <p className="text-label mb-3">Welcome back</p>
          <h1 className="font-display text-3xl sm:text-4xl font-semibold tracking-tighter" data-testid="member-dashboard-greeting">
            Hello, {displayName} ⚡
          </h1>
          <p className="text-sm text-muted-foreground mt-2">
            {loading ? "Loading your activity..." : `You have ${upcoming.length} upcoming booking${upcoming.length === 1 ? "" : "s"}.`}
          </p>
          {profile && !profile.isProfileComplete && (
            <p className="text-sm text-teal-600 dark:text-teal-400 mt-2">
              <Link to="/profile" className="underline font-medium">Complete your profile</Link> for better game matches.
            </p>
          )}
        </div>
        <div className="flex gap-2">
          <Link to="/profile">
            <Button variant="outline" data-testid="dash-profile-button" className="hidden sm:inline-flex gap-1.5">
              <UserCircle className="h-4 w-4" /> Profile
            </Button>
          </Link>
          <Link to="/games">
            <Button data-testid="dash-find-games" className="bg-foreground text-background hover:bg-foreground/90">Find games</Button>
          </Link>
        </div>
      </div>

      <div className="grid grid-cols-2 md:grid-cols-4 gap-4 mb-8">
        <StatCard icon={Calendar} label="Upcoming" value={upcoming.length} accent="text-teal-500" />
        <StatCard icon={Trophy} label="Total bookings" value={bookings.length} accent="text-blue-500" />
        <StatCard icon={Heart} label="Fav sports" value={profile?.favoriteSports?.length || 0} accent="text-rose-500" />
        <StatCard icon={UserCircle} label="Play level" value={profile?.playLevel || "—"} accent="text-amber-500" />
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        <section className="lg:col-span-2">
          <div className="flex items-center justify-between mb-4">
            <h2 className="font-display text-xl font-semibold">Upcoming bookings</h2>
            <Link to="/games" data-testid="dash-browse-link" className="text-xs text-muted-foreground hover:text-foreground inline-flex items-center">
              Browse <ChevronRight className="h-3 w-3" />
            </Link>
          </div>
          <div className="space-y-3">
            {upcoming.length === 0 && (
              <div className="rounded-lg border border-dashed border-border p-8 text-center text-sm text-muted-foreground">
                No upcoming bookings yet. <Link to="/games" className="text-teal-500 underline">Browse games</Link>
              </div>
            )}
            {upcoming.map((b) => (
              <div key={b.id} className="rounded-lg border border-border bg-card p-5">
                <div className="flex items-start justify-between gap-4">
                  <div className="flex-1 space-y-2">
                    <Badge className="bg-emerald-500/15 text-emerald-600 dark:text-emerald-400 border-emerald-500/30 hover:bg-emerald-500/15 capitalize">
                      {b.status}
                    </Badge>
                    <h3 className="font-display font-semibold text-lg">{b.title}</h3>
                    <div className="flex flex-wrap items-center gap-x-4 gap-y-1 text-xs text-muted-foreground">
                      <span className="inline-flex items-center gap-1"><Calendar className="h-3 w-3" />{b.date}</span>
                      {b.time && <span className="inline-flex items-center gap-1"><Clock className="h-3 w-3" />{b.time}</span>}
                      <span className="inline-flex items-center gap-1"><MapPin className="h-3 w-3" />{b.venue}</span>
                    </div>
                  </div>
                  <div className="text-right">
                    <p className="font-display text-xl font-semibold">{b.amount === 0 ? "Free" : `₹${b.amount}`}</p>
                    <p className="text-xs text-muted-foreground font-mono">#{String(b.id).slice(0, 8)}</p>
                  </div>
                </div>
              </div>
            ))}
          </div>

          {past.length > 0 && (
            <div className="mt-10">
              <h2 className="font-display text-xl font-semibold mb-4">Past bookings</h2>
              <div className="rounded-lg border border-border bg-card divide-y divide-border">
                {past.map((b) => (
                  <div key={b.id} className="p-4 flex justify-between text-sm">
                    <div>
                      <p className="font-medium">{b.title}</p>
                      <p className="text-xs text-muted-foreground">{b.venue}</p>
                    </div>
                    <Badge variant="outline" className="capitalize">{b.status}</Badge>
                  </div>
                ))}
              </div>
            </div>
          )}
        </section>

        <aside className="space-y-6">
          <div className="rounded-lg border border-border bg-card p-6">
            <p className="text-label mb-4">Communities</p>
            {communities.length === 0 ? (
              <p className="text-sm text-muted-foreground">No communities yet.</p>
            ) : (
              <ul className="space-y-3">
                {communities.map((c) => (
                  <li key={c.id}>
                    <Link to={`/communities/${c.id}`} className="flex items-center gap-3 group">
                      <img src={c.image} alt="" className="h-10 w-10 rounded-md object-cover" />
                      <div className="flex-1 min-w-0">
                        <p className="text-sm font-medium truncate group-hover:text-teal-500 transition-colors">{c.name}</p>
                        <p className="text-xs text-muted-foreground truncate">{c.location}</p>
                      </div>
                    </Link>
                  </li>
                ))}
              </ul>
            )}
          </div>
          <div className="rounded-lg border border-border bg-card p-6 space-y-3">
            <p className="text-label">Profile</p>
            <Row k="Name" v={profile?.displayName || "—"} />
            <Row k="Phone" v={profile?.phoneNumber ? `+91 ${profile.phoneNumber}` : "—"} />
            <Row k="Email" v={profile?.email || "—"} />
            <Row k="Level" v={profile?.playLevel || "—"} />
            <Row k="Gender" v={profile?.gender || "—"} />
            <Link to="/profile">
              <Button variant="outline" size="sm" className="w-full mt-2" data-testid="dash-edit-profile">Edit profile</Button>
            </Link>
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
    <div className="flex justify-between text-sm gap-4">
      <span className="text-muted-foreground shrink-0">{k}</span>
      <span className="font-medium text-right truncate">{v}</span>
    </div>
  );
}
