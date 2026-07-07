import { useEffect, useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { SPORTS, sportTypeToId } from "@/lib/constants/sports";
import { eventsApi } from "@/lib/api/events";
import { gamesApi } from "@/lib/api/games";
import { mapGameToRow } from "@/lib/mappers";
import { GameRow } from "@/components/GameRow";
import { NearbyFilterBanner } from "@/components/NearbyFilterBanner";
import { useMemberNearbyContext } from "@/hooks/useMemberNearbyContext";
import { useAuth } from "@/context/AuthContext";
import { Input } from "@/components/ui/input";
import { Search, Calendar } from "lucide-react";
import { toast } from "sonner";

function mapPublishedBatchToRow(event, batch) {
  return {
    id: batch.batchId,
    eventBatchId: batch.batchId,
    communityId: event.communityId,
    communityName: event.communityName,
    title: `${event.title} · ${batch.batchName}`,
    sport: sportTypeToId(event.sportType),
    date: event.eventDate,
    time: batch.startTime?.slice(0, 5),
    duration: 60,
    venue: event.venueName,
    booked: batch.bookedCount ?? Math.max(0, batch.maxSlots - batch.availableSlots),
    capacity: batch.maxSlots,
    price: batch.pricePerPlayer,
    skill: batch.skillLevel,
    status: batch.status,
    distanceKm: event.distanceKm ?? null,
  };
}

export default function Games() {
  const { isMember } = useAuth();
  const nearby = useMemberNearbyContext();
  const [q, setQ] = useState("");
  const [sport, setSport] = useState("all");
  const [showFull, setShowFull] = useState(true);
  const [publishedEvents, setPublishedEvents] = useState([]);
  const [legacyGames, setLegacyGames] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    Promise.all([
      eventsApi.getPublished().catch(() => []),
      gamesApi.list().catch(() => ({ items: [] })),
    ])
      .then(([events, gamesRes]) => {
        setPublishedEvents(events || []);
        setLegacyGames((gamesRes.items || []).map(mapGameToRow));
      })
      .catch((e) => toast.error(e.message || "Failed to load games"))
      .finally(() => setLoading(false));
  }, []);

  const allGames = useMemo(() => {
    const eventRows = [];
    for (const event of publishedEvents) {
      for (const batch of event.batches || []) {
        eventRows.push(mapPublishedBatchToRow(event, batch));
      }
    }
    return [...eventRows, ...legacyGames];
  }, [publishedEvents, legacyGames]);

  const filteredGames = useMemo(() => {
    return allGames.filter((g) => {
      const matchSport = sport === "all" || g.sport === sport;
      const matchQ = !q || (g.title + g.venue + (g.communityName || "")).toLowerCase().includes(q.toLowerCase());
      const matchAvail = showFull || g.booked < g.capacity;
      return matchSport && matchQ && matchAvail;
    });
  }, [allGames, q, sport, showFull]);

  const openCount = filteredGames.filter((g) => g.booked < g.capacity).length;

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-10" data-testid="games-page">
      <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-4 mb-8">
        <div>
          <p className="text-label mb-3">This week</p>
          <h1 className="font-display text-3xl sm:text-4xl lg:text-5xl font-semibold tracking-tighter">Upcoming games</h1>
          <p className="text-sm text-muted-foreground mt-2 inline-flex items-center gap-1">
            <Calendar className="h-3.5 w-3.5" /> Book open slots near you
          </p>
        </div>
        <div className="flex gap-2 w-full sm:w-auto">
          <div className="relative flex-1 sm:w-64">
            <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
            <Input data-testid="games-search-input" placeholder="Search games..." className="pl-9 h-11" value={q} onChange={(e) => setQ(e.target.value)} />
          </div>
        </div>
      </div>

      {nearby.active && <NearbyFilterBanner pincode={nearby.pincode} />}
      {isMember && !nearby.loading && !nearby.active && (
        <div className="mb-6 rounded-lg border border-dashed border-border bg-card/40 px-4 py-3 text-sm text-muted-foreground">
          Add your pincode in{" "}
          <Link to="/profile" className="text-teal-600 dark:text-teal-400 underline font-medium">
            profile settings
          </Link>{" "}
          to see games within 10 km of you.
        </div>
      )}

      <div className="flex flex-wrap items-center gap-2 mb-6">
        <button
          data-testid="games-filter-all"
          onClick={() => setSport("all")}
          className={`rounded-full px-4 py-1.5 text-xs font-medium border transition-colors ${
            sport === "all" ? "bg-foreground text-background border-foreground" : "bg-card border-border hover:bg-secondary"
          }`}
        >
          All
        </button>
        {SPORTS.map((s) => (
          <button
            key={s.id}
            data-testid={`games-filter-${s.id}`}
            onClick={() => setSport(s.id)}
            className={`rounded-full px-3 py-1.5 text-xs font-medium border transition-colors inline-flex items-center gap-1.5 ${
              sport === s.id ? "bg-foreground text-background border-foreground" : "bg-card border-border hover:bg-secondary"
            }`}
          >
            <span aria-hidden>{s.icon}</span>
            {s.name}
          </button>
        ))}
        <div className="flex-1" />
        <label className="inline-flex items-center gap-2 text-xs text-muted-foreground cursor-pointer">
          <input
            data-testid="games-toggle-show-full"
            type="checkbox"
            checked={showFull}
            onChange={(e) => setShowFull(e.target.checked)}
            className="h-4 w-4 rounded border-border"
          />
          Show full / waitlist games
        </label>
      </div>

      {loading ? (
        <p className="text-sm text-muted-foreground">Loading games...</p>
      ) : (
        <>
          <p className="text-sm text-muted-foreground mb-4">
            {filteredGames.length} {filteredGames.length === 1 ? "game" : "games"}
            {openCount < filteredGames.length && ` · ${openCount} with open slots`}
          </p>
          {filteredGames.length === 0 ? (
            <div className="rounded-lg border border-dashed border-border bg-card/40 p-12 text-center">
              <p className="font-display text-xl font-semibold">
                {nearby.active ? "No games within 10 km" : "No games available right now"}
              </p>
              <p className="text-sm text-muted-foreground mt-1">
                {nearby.active
                  ? "Try updating your pincode in profile or check back soon."
                  : "Check back soon or browse communities."}
              </p>
            </div>
          ) : (
            <div className="space-y-3">{filteredGames.map((g) => <GameRow key={g.id} g={g} />)}</div>
          )}
        </>
      )}
    </div>
  );
}
