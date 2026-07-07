import { useEffect, useState } from "react";
import { useParams, Link, Navigate, useLocation } from "react-router-dom";
import { useAuth } from "@/context/AuthContext";
import { gamesApi } from "@/lib/api/games";
import { eventsApi } from "@/lib/api/events";
import { waitlistApi } from "@/lib/api/waitlist";
import { mapGameToRow } from "@/lib/mappers";
import { SportChip } from "@/components/SportIcon";
import { Button } from "@/components/ui/button";
import { ArrowLeft, BellRing, Hourglass, CheckCircle2 } from "lucide-react";
import { toast } from "sonner";

export default function Waitlist() {
  const { id, batchId } = useParams();
  const location = useLocation();
  const { isAuthenticated } = useAuth();
  const [game, setGame] = useState(null);
  const [batch, setBatch] = useState(null);
  const [loading, setLoading] = useState(true);
  const [joined, setJoined] = useState(false);
  const [position, setPosition] = useState(null);
  const [joining, setJoining] = useState(false);

  const isBatch = location.pathname.includes("/batches/");
  const resourceId = isBatch ? batchId : id;

  useEffect(() => {
    if (isBatch) {
      eventsApi
        .getBatchDetails(resourceId)
        .then(setBatch)
        .catch(() => setBatch(null))
        .finally(() => setLoading(false));
    } else {
      gamesApi
        .getById(resourceId)
        .then((g) => setGame(mapGameToRow(g)))
        .catch(() => setGame(null))
        .finally(() => setLoading(false));
    }
  }, [resourceId, isBatch]);

  if (!isAuthenticated) {
    return <Navigate to="/login" state={{ from: location.pathname }} replace />;
  }

  if (loading) {
    return <div className="max-w-xl mx-auto px-4 py-16 text-center text-muted-foreground">Loading...</div>;
  }

  const title = batch?.eventTitle || game?.title;
  const subtitle = batch ? `${batch.batchName} · ${batch.communityName}` : game?.communityName;
  const capacity = batch ? batch.maxSlots : game?.capacity;
  const booked = batch ? batch.bookedCount : game?.booked;

  if (!title) return <Navigate to="/games" replace />;

  const handleJoin = async () => {
    setJoining(true);
    try {
      const res = isBatch ? await waitlistApi.joinBatch(resourceId) : await waitlistApi.joinGame(resourceId);
      setPosition(res.queuePosition ?? res.QueuePosition);
      setJoined(true);
      toast.success(`You're #${res.queuePosition} in line. We'll notify you if a slot opens.`);
    } catch (err) {
      toast.error(err.message || "Could not join waitlist");
    } finally {
      setJoining(false);
    }
  };

  return (
    <div className="max-w-2xl mx-auto px-4 sm:px-6 lg:px-8 py-12" data-testid="waitlist-page">
      <Link to="/games" className="text-sm text-muted-foreground hover:text-foreground inline-flex items-center gap-1.5 mb-6">
        <ArrowLeft className="h-4 w-4" /> Back to games
      </Link>

      <div className="rounded-xl border border-border bg-card p-6 sm:p-10 text-center space-y-6">
        <div className="mx-auto h-20 w-20 rounded-full bg-amber-500/15 flex items-center justify-center">
          {joined ? <CheckCircle2 className="h-10 w-10 text-emerald-500" /> : <Hourglass className="h-10 w-10 text-amber-500" />}
        </div>
        <div className="space-y-2">
          {(game?.sport || batch?.sportType) && <SportChip id={(game?.sport || batch?.sportType)?.toLowerCase()} />}
          <h1 className="font-display text-3xl sm:text-4xl font-semibold tracking-tighter">
            {joined ? "You're on the waitlist" : "This game is full"}
          </h1>
          <p className="text-sm text-muted-foreground">{title} · {subtitle}</p>
        </div>

        <div className="rounded-lg border border-border bg-secondary/30 p-6 text-left space-y-3">
          <Row label="Capacity" value={`${booked} / ${capacity}`} />
          <Row label="Your position" value={joined ? `#${position}` : "—"} highlight={joined} />
        </div>

        {!joined ? (
          <Button
            data-testid="waitlist-join-button"
            size="lg"
            disabled={joining}
            className="w-full sm:w-auto bg-foreground text-background hover:bg-foreground/90 h-12"
            onClick={handleJoin}
          >
            <BellRing className="h-4 w-4" /> {joining ? "Joining..." : "Join waitlist"}
          </Button>
        ) : (
          <Link to="/dashboard"><Button data-testid="waitlist-go-dashboard" variant="outline">Go to my activity</Button></Link>
        )}
      </div>
    </div>
  );
}

function Row({ label, value, highlight }) {
  return (
    <div className="flex justify-between text-sm">
      <span className="text-muted-foreground">{label}</span>
      <span className={`font-medium ${highlight ? "font-display text-amber-500 text-lg font-semibold" : ""}`}>{value}</span>
    </div>
  );
}
