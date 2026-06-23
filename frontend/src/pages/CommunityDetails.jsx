import { useParams, Link } from "react-router-dom";
import { findCommunity, gamesForCommunity } from "@/lib/mockData";
import { SportChip } from "@/components/SportIcon";
import { GameRow } from "@/components/GameRow";
import { Button } from "@/components/ui/button";
import { Avatar, AvatarImage, AvatarFallback } from "@/components/ui/avatar";
import { MapPin, Users, Star, ArrowLeft, Calendar, Trophy } from "lucide-react";

export default function CommunityDetails() {
  const { id } = useParams();
  const c = findCommunity(id);
  const games = c ? gamesForCommunity(c.id) : [];

  if (!c) return (
    <div className="max-w-3xl mx-auto px-4 py-20 text-center">
      <h1 className="font-display text-3xl font-semibold">Community not found</h1>
      <Link to="/communities" className="text-sm text-teal-500 mt-4 inline-block">← Back to communities</Link>
    </div>
  );

  return (
    <div data-testid="community-details-page">
      {/* Hero */}
      <div className="relative h-64 sm:h-80 overflow-hidden">
        <img src={c.cover} alt={c.name} className="w-full h-full object-cover" />
        <div className="absolute inset-0 bg-gradient-to-t from-background via-background/40 to-transparent" />
      </div>
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 -mt-20 relative pb-12">
        <Link to="/communities" data-testid="community-back-link" className="text-sm text-muted-foreground hover:text-foreground inline-flex items-center gap-1.5 mb-4">
          <ArrowLeft className="h-4 w-4" /> All communities
        </Link>
        <div className="rounded-xl border border-border bg-card p-6 sm:p-8 shadow-sm">
          <div className="flex flex-col sm:flex-row sm:items-end gap-4 sm:gap-6">
            <div className="flex-1 space-y-3">
              <SportChip id={c.sport} />
              <h1 className="font-display text-3xl sm:text-5xl font-semibold tracking-tighter">{c.name}</h1>
              <div className="flex flex-wrap items-center gap-x-4 gap-y-1 text-sm text-muted-foreground">
                <span className="inline-flex items-center gap-1"><MapPin className="h-3.5 w-3.5" />{c.location}</span>
                <span className="inline-flex items-center gap-1"><Users className="h-3.5 w-3.5" />{c.members} members</span>
                <span className="inline-flex items-center gap-1"><Star className="h-3.5 w-3.5 fill-amber-400 text-amber-400" />{c.rating} · 127 reviews</span>
              </div>
            </div>
            <div className="flex gap-2">
              <Button data-testid="community-favorite-button" variant="outline" size="lg">★ Favorite</Button>
              <Button data-testid="community-join-button" size="lg" className="bg-foreground text-background hover:bg-foreground/90">Join community</Button>
            </div>
          </div>
        </div>

        {/* 2-col layout */}
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6 mt-8">
          <div className="lg:col-span-2 space-y-8">
            <section>
              <h2 className="font-display text-xl font-semibold mb-3">About this community</h2>
              <p className="text-sm text-muted-foreground leading-relaxed">{c.bio} Join us for regular games, friendly competition and a strong community vibe. All skill levels welcome — we run separate beginner and advanced sessions.</p>
              <div className="flex flex-wrap gap-2 mt-4">
                {c.tags.map((t) => <span key={t} className="sport-chip">#{t}</span>)}
              </div>
            </section>

            <section>
              <div className="flex items-center justify-between mb-4">
                <h2 className="font-display text-xl font-semibold">Upcoming games</h2>
                <span className="text-xs text-muted-foreground font-mono">{games.length} scheduled</span>
              </div>
              {games.length === 0 ? (
                <div className="rounded-lg border border-dashed border-border p-8 text-center text-sm text-muted-foreground">
                  No upcoming games. Check back soon.
                </div>
              ) : (
                <div className="space-y-3">{games.map((g) => <GameRow key={g.id} g={g} />)}</div>
              )}
            </section>
          </div>

          {/* Sidebar */}
          <aside className="space-y-4">
            <div className="rounded-lg border border-border bg-card p-6">
              <p className="text-label mb-4">Community admin</p>
              <div className="flex items-center gap-3">
                <Avatar className="h-12 w-12">
                  <AvatarImage src={c.admin.avatar} />
                  <AvatarFallback>{c.admin.name[0]}</AvatarFallback>
                </Avatar>
                <div>
                  <p className="font-semibold">{c.admin.name}</p>
                  <p className="text-xs text-muted-foreground">Verified · Hosting since 2024</p>
                </div>
              </div>
              <Button data-testid="community-message-admin-button" variant="outline" className="w-full mt-4" size="sm">Message admin</Button>
            </div>
            <div className="rounded-lg border border-border bg-card p-6 space-y-3">
              <p className="text-label">Quick stats</p>
              <Stat icon={Calendar} label="Games this month" value="14" />
              <Stat icon={Trophy} label="Tournaments hosted" value="6" />
              <Stat icon={Users} label="Avg. attendance" value="92%" />
            </div>
          </aside>
        </div>
      </div>
    </div>
  );
}

function Stat({ icon: Icon, label, value }) {
  return (
    <div className="flex items-center justify-between text-sm">
      <span className="inline-flex items-center gap-2 text-muted-foreground"><Icon className="h-4 w-4" />{label}</span>
      <span className="font-display font-semibold">{value}</span>
    </div>
  );
}
