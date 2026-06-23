import { useState, useMemo } from "react";
import { COMMUNITIES, SPORTS } from "@/lib/mockData";
import { CommunityCard } from "@/components/CommunityCard";
import { Input } from "@/components/ui/input";
import { Search, MapPin } from "lucide-react";

export default function Communities() {
  const [q, setQ] = useState("");
  const [sport, setSport] = useState("all");

  const filtered = useMemo(() => {
    return COMMUNITIES.filter((c) => {
      const matchSport = sport === "all" || c.sport === sport;
      const matchQ = !q || (c.name + c.location + c.bio).toLowerCase().includes(q.toLowerCase());
      return matchSport && matchQ;
    });
  }, [q, sport]);

  return (
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-10" data-testid="communities-page">
      <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-4 mb-8">
        <div>
          <p className="text-label mb-3">Discover</p>
          <h1 className="font-display text-3xl sm:text-4xl lg:text-5xl font-semibold tracking-tighter">Communities near you</h1>
          <p className="text-sm text-muted-foreground mt-2 inline-flex items-center gap-1"><MapPin className="h-3.5 w-3.5" /> Showing all cities · Mumbai, Bengaluru, Gurgaon</p>
        </div>
        <div className="relative w-full sm:max-w-xs">
          <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
          <Input
            data-testid="communities-search-input"
            placeholder="Search by name, location..."
            className="pl-9 h-11"
            value={q}
            onChange={(e) => setQ(e.target.value)}
          />
        </div>
      </div>

      {/* Sport filter chips */}
      <div className="flex items-center gap-2 overflow-x-auto pb-3 mb-6 -mx-4 px-4 sm:mx-0 sm:px-0">
        <button
          data-testid="filter-sport-all"
          onClick={() => setSport("all")}
          className={`shrink-0 rounded-full px-4 py-1.5 text-xs font-medium border transition-colors ${
            sport === "all" ? "bg-foreground text-background border-foreground" : "bg-card border-border hover:bg-secondary"
          }`}
        >All sports</button>
        {SPORTS.map((s) => (
          <button
            key={s.id}
            data-testid={`filter-sport-${s.id}`}
            onClick={() => setSport(s.id)}
            className={`shrink-0 rounded-full px-3 py-1.5 text-xs font-medium border transition-colors inline-flex items-center gap-1.5 ${
              sport === s.id ? "bg-foreground text-background border-foreground" : "bg-card border-border hover:bg-secondary"
            }`}
          ><span aria-hidden>{s.icon}</span>{s.name}</button>
        ))}
      </div>

      <p className="text-sm text-muted-foreground mb-4">{filtered.length} communities</p>
      {filtered.length === 0 ? (
        <div className="rounded-lg border border-dashed border-border bg-card/40 p-12 text-center">
          <p className="font-display text-xl font-semibold">No communities match your filters</p>
          <p className="text-sm text-muted-foreground mt-1">Try clearing the search or picking another sport.</p>
        </div>
      ) : (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4 md:gap-6">
          {filtered.map((c) => <CommunityCard key={c.id} c={c} />)}
        </div>
      )}
    </div>
  );
}
