import { useEffect, useMemo, useState } from "react";
import { useParams, Link } from "react-router-dom";
import { communitiesApi } from "@/lib/api/communities";
import { eventsApi } from "@/lib/api/events";
import { gamesApi } from "@/lib/api/games";
import { mapCommunityToCard, mapGameToRow } from "@/lib/mappers";
import { sportTypeToId } from "@/lib/constants/sports";
import { SportChip } from "@/components/SportIcon";
import { GameRow } from "@/components/GameRow";
import { Button } from "@/components/ui/button";
import { MapPin, Users, ArrowLeft, Calendar } from "lucide-react";
import { toast } from "sonner";

export default function CommunityDetails() {
  const { id } = useParams();
  const [community, setCommunity] = useState(null);
  const [games, setGames] = useState([]);
  const [events, setEvents] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    if (!id) return;
    Promise.all([
      communitiesApi.getById(id),
      gamesApi.list({ pageSize: 100 }),
      eventsApi.getPublished(),
    ])
      .then(([c, gamesRes, allEvents]) => {
        setCommunity(mapCommunityToCard(c));
        setGames(
          (gamesRes.items || [])
            .filter((g) => g.communityId === id)
            .map(mapGameToRow)
        );
        setEvents((allEvents || []).filter((e) => e.communityId === id));
      })
      .catch((e) => {
        toast.error(e.message || "Failed to load community");
        setCommunity(null);
      })
      .finally(() => setLoading(false));
  }, [id]);

  const eventBatches = useMemo(() => {
    const rows = [];
    for (const event of events) {
      for (const batch of event.batches || []) {
        rows.push({
          id: batch.batchId,
          eventBatchId: batch.batchId,
          communityName: event.communityName,
          title: `${event.title} · ${batch.batchName}`,
          sport: sportTypeToId(event.sportType),
          date: event.eventDate,
          time: batch.startTime?.slice(0, 5),
          duration: 60,
          venue: event.venueName,
          booked: batch.maxSlots - batch.availableSlots,
          capacity: batch.maxSlots,
          price: batch.pricePerPlayer,
          skill: batch.skillLevel,
        });
      }
    }
    return rows;
  }, [events]);

  const allGames = [...eventBatches, ...games];

  if (loading) {
    return <div className="max-w-3xl mx-auto px-4 py-20 text-center text-muted-foreground">Loading community...</div>;
  }

  if (!community) {
    return (
      <div className="max-w-3xl mx-auto px-4 py-20 text-center">
        <h1 className="font-display text-3xl font-semibold">Community not found</h1>
        <Link to="/communities" className="text-sm text-teal-500 mt-4 inline-block">← Back to communities</Link>
      </div>
    );
  }

  return (
    <div data-testid="community-details-page">
      <div className="relative h-64 sm:h-80 overflow-hidden bg-secondary">
        <img src={community.image} alt={community.name} className="w-full h-full object-cover" />
        <div className="absolute inset-0 bg-gradient-to-t from-background via-background/40 to-transparent" />
      </div>
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 -mt-20 relative pb-12">
        <Link to="/communities" data-testid="community-back-link" className="text-sm text-muted-foreground hover:text-foreground inline-flex items-center gap-1.5 mb-4">
          <ArrowLeft className="h-4 w-4" /> All communities
        </Link>
        <div className="rounded-xl border border-border bg-card p-6 sm:p-8 shadow-sm">
          <div className="flex flex-col sm:flex-row sm:items-end gap-4 sm:gap-6">
            <div className="flex-1 space-y-3">
              <SportChip id={community.sport} />
              <h1 className="font-display text-3xl sm:text-5xl font-semibold tracking-tighter">{community.name}</h1>
              <div className="flex flex-wrap items-center gap-x-4 gap-y-1 text-sm text-muted-foreground">
                <span className="inline-flex items-center gap-1"><MapPin className="h-3.5 w-3.5" />{community.location}</span>
                <span className="inline-flex items-center gap-1"><Users className="h-3.5 w-3.5" />{community.members} members</span>
              </div>
            </div>
            <Link to="/games">
              <Button data-testid="community-join-button" size="lg" className="bg-foreground text-background hover:bg-foreground/90">
                Browse games
              </Button>
            </Link>
          </div>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6 mt-8">
          <div className="lg:col-span-2 space-y-8">
            <section>
              <h2 className="font-display text-xl font-semibold mb-3">About this community</h2>
              <p className="text-sm text-muted-foreground leading-relaxed">{community.bio || "No description yet."}</p>
            </section>

            <section>
              <div className="flex items-center justify-between mb-4">
                <h2 className="font-display text-xl font-semibold">Upcoming games</h2>
                <span className="text-xs text-muted-foreground font-mono inline-flex items-center gap-1">
                  <Calendar className="h-3 w-3" />{allGames.length} scheduled
                </span>
              </div>
              {allGames.length === 0 ? (
                <div className="rounded-lg border border-dashed border-border p-8 text-center text-sm text-muted-foreground">
                  No upcoming games. Check back soon.
                </div>
              ) : (
                <div className="space-y-3">{allGames.map((g) => <GameRow key={g.id} g={g} />)}</div>
              )}
            </section>
          </div>
        </div>
      </div>
    </div>
  );
}
