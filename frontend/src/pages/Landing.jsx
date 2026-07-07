import { Link } from "react-router-dom";
import { useEffect, useState } from "react";
import { useAuth } from "@/context/AuthContext";
import { Button } from "@/components/ui/button";
import { SPORTS } from "@/lib/constants/sports";
import { communitiesApi } from "@/lib/api/communities";
import { mapCommunityToCard } from "@/lib/mappers";
import { CommunityCard } from "@/components/CommunityCard";
import { ArrowRight, Calendar, CreditCard, Users, Zap, Shield, BarChart3, Sparkles } from "lucide-react";

const TESTIMONIALS = [
  { name: "Rohan Mehta", role: "Community Admin · Bandra Ballers", quote: "Cut my admin time by 80%. Bookings, payments, waitlists — all in one place.", avatar: "https://images.unsplash.com/photo-1534528741775-53994a69daeb?w=120&q=80" },
  { name: "Priya Nair", role: "Player · Mumbai", quote: "Found my weekend football crew in two taps. Payments are seamless.", avatar: "https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=120&q=80" },
  { name: "Arjun Patel", role: "Player · Bengaluru", quote: "Waitlists actually work. Got notified and booked within minutes.", avatar: "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=120&q=80" },
];

const features = [
  { icon: Calendar, title: "Smart scheduling", desc: "Recurring games, auto-publish, time-zone smart." },
  { icon: CreditCard, title: "Online payments", desc: "Cards, UPI, wallets. Refunds in one click." },
  { icon: Users, title: "Live waitlists", desc: "Slots fill up — waitlists kick in automatically." },
  { icon: BarChart3, title: "Built-in analytics", desc: "Track revenue, attendance and engagement." },
  { icon: Shield, title: "Verified communities", desc: "Trusted admins, no-show protection." },
  { icon: Zap, title: "Mobile-first", desc: "Find and book a game in under 30 seconds." },
];

export default function Landing() {
  const { isAuthenticated, isMember, isCommunityAdmin, isSuperAdmin } = useAuth();
  const [communities, setCommunities] = useState([]);

  useEffect(() => {
    communitiesApi.list({ pageSize: 6 }).then((res) => {
      setCommunities((res.items || []).map(mapCommunityToCard));
    }).catch(() => setCommunities([]));
  }, []);

  return (
    <div data-testid="landing-page">
      {/* HERO */}
      <section className="relative pd-gradient overflow-hidden">
        <div className="absolute inset-0 grid-pattern opacity-50" />
        <div className="relative max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 pt-16 sm:pt-24 pb-20">
          <div className="max-w-3xl space-y-6 animate-fade-up">
            <span className="inline-flex items-center gap-2 rounded-full border border-border bg-card px-3 py-1 text-xs font-medium">
              <Sparkles className="h-3 w-3 text-teal-500" />
              <span className="text-muted-foreground">Now live in Mumbai, Bengaluru & Gurgaon</span>
            </span>
            <h1 className="font-display font-bold text-4xl sm:text-5xl lg:text-7xl tracking-tighter leading-[1.05]">
              Find your sport.<br />
              <span className="text-muted-foreground">Find your people.</span>
            </h1>
            <p className="text-base sm:text-lg text-muted-foreground max-w-xl">
              The operating system for sports communities. Discover games, book slots, manage waitlists — all in one beautifully simple app.
            </p>
            <div className="flex flex-wrap gap-3 pt-2">
              {isAuthenticated ? (
                isMember ? (
                  <>
                    <Link to="/dashboard">
                      <Button data-testid="hero-dashboard-button" size="lg" className="bg-foreground text-background hover:bg-foreground/90 h-12 px-6">
                        My activity <ArrowRight className="h-4 w-4" />
                      </Button>
                    </Link>
                    <Link to="/profile">
                      <Button data-testid="hero-profile-button" size="lg" variant="outline" className="h-12 px-6">
                        My profile
                      </Button>
                    </Link>
                  </>
                ) : isCommunityAdmin ? (
                  <Link to="/admin">
                    <Button data-testid="hero-admin-panel-button" size="lg" className="bg-foreground text-background hover:bg-foreground/90 h-12 px-6">
                      Go to admin panel <ArrowRight className="h-4 w-4" />
                    </Button>
                  </Link>
                ) : isSuperAdmin ? (
                  <Link to="/platform">
                    <Button data-testid="hero-platform-button" size="lg" className="bg-foreground text-background hover:bg-foreground/90 h-12 px-6">
                      Go to platform <ArrowRight className="h-4 w-4" />
                    </Button>
                  </Link>
                ) : null
              ) : (
                <>
                  <Link to="/communities">
                    <Button data-testid="hero-explore-button" size="lg" className="bg-foreground text-background hover:bg-foreground/90 h-12 px-6">
                      Explore communities <ArrowRight className="h-4 w-4" />
                    </Button>
                  </Link>
                  <Link to="/admin">
                    <Button data-testid="hero-admin-button" size="lg" variant="outline" className="h-12 px-6">
                      I&apos;m a community admin
                    </Button>
                  </Link>
                </>
              )}
            </div>
            <div className="flex items-center gap-6 pt-4 text-sm text-muted-foreground">
              <div><span className="font-display text-2xl font-bold text-foreground">12k+</span> Active members</div>
              <div className="h-8 w-px bg-border" />
              <div><span className="font-display text-2xl font-bold text-foreground">340</span> Communities</div>
              <div className="h-8 w-px bg-border" />
              <div><span className="font-display text-2xl font-bold text-foreground">94%</span> Show-up rate</div>
            </div>
          </div>
        </div>
      </section>

      {/* SPORTS STRIP */}
      <section className="border-y border-border bg-card/30">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-6">
          <div className="flex items-center gap-3 sm:gap-4 overflow-x-auto pb-1">
            <span className="text-label whitespace-nowrap shrink-0">Built for</span>
            {SPORTS.map((s) => (
              <div key={s.id} className="sport-chip whitespace-nowrap shrink-0" data-testid={`landing-sport-${s.id}`}>
                <span aria-hidden>{s.icon}</span>{s.name}
              </div>
            ))}
          </div>
        </div>
      </section>

      {/* FEATURES BENTO */}
      <section className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-20">
        <div className="max-w-2xl mb-12">
          <p className="text-label mb-3">Why PlayDistrict</p>
          <h2 className="font-display text-3xl sm:text-4xl lg:text-5xl font-semibold tracking-tighter">
            Everything you need to run a community.
          </h2>
        </div>
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4 md:gap-6">
          {features.map((f) => (
            <div key={f.title} className="rounded-lg border border-border bg-card p-6 transition-colors hover:bg-secondary/30">
              <div className="h-10 w-10 rounded-md bg-secondary flex items-center justify-center mb-4">
                <f.icon className="h-5 w-5 text-teal-500" />
              </div>
              <h3 className="font-display font-semibold text-lg mb-1">{f.title}</h3>
              <p className="text-sm text-muted-foreground">{f.desc}</p>
            </div>
          ))}
        </div>
      </section>

      {/* FEATURED COMMUNITIES */}
      <section className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
        <div className="flex items-end justify-between mb-8 gap-4">
          <div>
            <p className="text-label mb-3">Trending now</p>
            <h2 className="font-display text-3xl sm:text-4xl font-semibold tracking-tighter">Featured communities</h2>
          </div>
          <Link to="/communities" data-testid="landing-view-all-link" className="text-sm font-medium hidden sm:inline-flex items-center gap-1 hover:text-teal-500 transition-colors">
            View all <ArrowRight className="h-4 w-4" />
          </Link>
        </div>
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4 md:gap-6">
          {communities.length === 0 ? (
            <p className="text-sm text-muted-foreground col-span-full">Communities coming soon — check back shortly.</p>
          ) : (
            communities.map((c) => <CommunityCard key={c.id} c={c} />)
          )}
        </div>
      </section>

      {/* TESTIMONIALS */}
      <section className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-20">
        <div className="grid grid-cols-1 lg:grid-cols-3 gap-4 md:gap-6">
          {TESTIMONIALS.map((t) => (
            <figure key={t.name} className="rounded-lg border border-border bg-card p-6">
              <blockquote className="font-display text-lg leading-snug">"{t.quote}"</blockquote>
              <figcaption className="mt-6 flex items-center gap-3">
                <img src={t.avatar} alt="" className="h-10 w-10 rounded-full object-cover" />
                <div className="text-sm">
                  <div className="font-semibold">{t.name}</div>
                  <div className="text-muted-foreground text-xs">{t.role}</div>
                </div>
              </figcaption>
            </figure>
          ))}
        </div>
      </section>

      {/* CTA */}
      <section className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 pb-20">
        <div className="rounded-2xl border border-border bg-gradient-to-br from-card via-card to-secondary/40 p-8 sm:p-14 text-center relative overflow-hidden">
          <div className="absolute inset-0 grid-pattern opacity-30" />
          <div className="relative space-y-5 max-w-2xl mx-auto">
            <h2 className="font-display text-3xl sm:text-5xl font-semibold tracking-tighter">Game on.</h2>
            <p className="text-muted-foreground">Join 12,000+ players already booking with PlayDistrict.</p>
            <div className="flex flex-wrap gap-3 justify-center">
              {isAuthenticated ? (
                isMember ? (
                  <>
                    <Link to="/dashboard"><Button data-testid="cta-dashboard-button" size="lg" className="bg-foreground text-background hover:bg-foreground/90">Go to my activity</Button></Link>
                    <Link to="/games"><Button data-testid="cta-browse-games-button" size="lg" variant="outline">Browse games</Button></Link>
                  </>
                ) : isCommunityAdmin ? (
                  <Link to="/admin"><Button data-testid="cta-admin-panel-button" size="lg" className="bg-foreground text-background hover:bg-foreground/90">Go to admin panel</Button></Link>
                ) : isSuperAdmin ? (
                  <Link to="/platform"><Button data-testid="cta-platform-button" size="lg" className="bg-foreground text-background hover:bg-foreground/90">Go to platform</Button></Link>
                ) : null
              ) : (
                <>
                  <Link to="/login"><Button data-testid="cta-signup-button" size="lg" className="bg-foreground text-background hover:bg-foreground/90">Sign up free</Button></Link>
                  <Link to="/games"><Button data-testid="cta-browse-games-button" size="lg" variant="outline">Browse games</Button></Link>
                </>
              )}
            </div>
          </div>
        </div>
      </section>
    </div>
  );
}
