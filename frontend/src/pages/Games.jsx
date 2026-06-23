import { useState, useMemo } from "react";
import { GAMES, SPORTS } from "@/lib/mockData";
import { GameRow } from "@/components/GameRow";
import { Input } from "@/components/ui/input";
import { Search, Calendar } from "lucide-react";

export default function Games() {
  const [q, setQ] = useState("");
  const [sport, setSport] = useState("all");
  const [showFull, setShowFull] = useState(true);

  const filtered = useMemo(() => {
    return GAMES.filter((g) => {
      const matchSport = sport === "all" || g.sport === sport;
      const matchQ = !q || (g.title + g.venue).toLowerCase().includes(q.toLowerCase());
      const matchAvail = showFull || g.booked < g.capacity;
      return matchSport && matchQ && matchAvail;
    }).sort((a, b) => new Date(a.date + "T" + a.time) - new Date(b.date + "T" + b.time));
  }, [q, sport, showFull]);

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-10" data-testid="games-page">
      <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-4 mb-8">
        <div>
          <p className="text-label mb-3">This week</p>
          <h1 className="font-display text-3xl sm:text-4xl lg:text-5xl font-semibold tracking-tighter">Upcoming games</h1>
          <p className="text-sm text-muted-foreground mt-2 inline-flex items-center gap-1"><Calendar className="h-3.5 w-3.5" /> Sorted by start time</p>
        </div>
        <div className="flex gap-2 w-full sm:w-auto">
          <div className="relative flex-1 sm:w-64">
            <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
            <Input data-testid="games-search-input" placeholder="Search games..." className="pl-9 h-11" value={q} onChange={(e) => setQ(e.target.value)} />
          </div>
        </div>
      </div>

      <div className="flex flex-wrap items-center gap-2 mb-6">
        <button
          data-testid="games-filter-all"
          onClick={() => setSport("all")}
          className={`rounded-full px-4 py-1.5 text-xs font-medium border transition-colors ${
            sport === "all" ? "bg-foreground text-background border-foreground" : "bg-card border-border hover:bg-secondary"
          }`}
        >All</button>
        {SPORTS.map((s) => (
          <button
            key={s.id}
            data-testid={`games-filter-${s.id}`}
            onClick={() => setSport(s.id)}
            className={`rounded-full px-3 py-1.5 text-xs font-medium border transition-colors inline-flex items-center gap-1.5 ${
              sport === s.id ? "bg-foreground text-background border-foreground" : "bg-card border-border hover:bg-secondary"
            }`}
          ><span aria-hidden>{s.icon}</span>{s.name}</button>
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

      <p className="text-sm text-muted-foreground mb-4">{filtered.length} games</p>
      {filtered.length === 0 ? (
        <div className="rounded-lg border border-dashed border-border bg-card/40 p-12 text-center">
          <p className="font-display text-xl font-semibold">No games match your filters</p>
        </div>
      ) : (
        <div className="space-y-3">{filtered.map((g) => <GameRow key={g.id} g={g} />)}</div>
      )}
    </div>
  );
}
