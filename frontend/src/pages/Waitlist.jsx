import { useState } from "react";
import { useParams, Link, Navigate } from "react-router-dom";
import { findGame, findCommunity } from "@/lib/mockData";
import { SportChip } from "@/components/SportIcon";
import { Button } from "@/components/ui/button";
import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import { Clock, ArrowLeft, BellRing, Hourglass, CheckCircle2 } from "lucide-react";
import { toast } from "sonner";

export default function Waitlist() {
  const { id } = useParams();
  const game = findGame(id);
  const community = game ? findCommunity(game.communityId) : null;
  const [joined, setJoined] = useState(false);

  if (!game) return <Navigate to="/games" replace />;
  const position = game.waitlist + 1;

  return (
    <div className="max-w-2xl mx-auto px-4 sm:px-6 lg:px-8 py-12" data-testid="waitlist-page">
      <Link to={`/games`} data-testid="waitlist-back-link" className="text-sm text-muted-foreground hover:text-foreground inline-flex items-center gap-1.5 mb-6">
        <ArrowLeft className="h-4 w-4" /> Back to games
      </Link>

      <div className="rounded-xl border border-border bg-card p-6 sm:p-10 text-center space-y-6">
        <div className="mx-auto h-20 w-20 rounded-full bg-amber-500/15 flex items-center justify-center">
          {joined ? <CheckCircle2 className="h-10 w-10 text-emerald-500" /> : <Hourglass className="h-10 w-10 text-amber-500" />}
        </div>
        <div className="space-y-2">
          <SportChip id={game.sport} />
          <h1 className="font-display text-3xl sm:text-4xl font-semibold tracking-tighter">
            {joined ? "You're on the waitlist" : "This game is full"}
          </h1>
          <p className="text-sm text-muted-foreground">{game.title} · {community?.name}</p>
        </div>

        <div className="rounded-lg border border-border bg-secondary/30 p-6 text-left space-y-3">
          <Row label="Capacity" value={`${game.booked} / ${game.capacity}`} />
          <Row label="Currently waitlisted" value={`${game.waitlist} ${game.waitlist === 1 ? "person" : "people"}`} />
          <Row label="Your position" value={joined ? `#${position}` : "—"} highlight={joined} />
          <Row label="Game starts in" value="2 days, 3 hours" />
        </div>

        {/* Mini queue visualization */}
        <div>
          <p className="text-label mb-3">Queue</p>
          <div className="flex items-center justify-center gap-1 flex-wrap">
            {Array.from({ length: game.waitlist }).map((_, i) => (
              <Avatar key={i} className="h-8 w-8 border-2 border-card -ml-2 first:ml-0">
                <AvatarFallback className="bg-secondary text-xs">{i + 1}</AvatarFallback>
              </Avatar>
            ))}
            {joined && (
              <Avatar className="h-9 w-9 border-2 border-amber-500 -ml-2">
                <AvatarFallback className="bg-amber-500 text-white text-xs font-bold">YOU</AvatarFallback>
              </Avatar>
            )}
          </div>
        </div>

        {!joined ? (
          <Button
            data-testid="waitlist-join-button"
            size="lg"
            className="w-full sm:w-auto bg-foreground text-background hover:bg-foreground/90 h-12"
            onClick={() => { setJoined(true); toast.success(`You're #${position} in line. We'll notify you if a slot opens.`); }}
          >
            <BellRing className="h-4 w-4" /> Join waitlist
          </Button>
        ) : (
          <div className="space-y-3">
            <p className="text-sm text-muted-foreground inline-flex items-center gap-1.5 justify-center">
              <Clock className="h-3.5 w-3.5" /> We'll auto-notify you the moment a slot opens up.
            </p>
            <Link to="/dashboard"><Button data-testid="waitlist-go-dashboard" variant="outline">Go to my activity</Button></Link>
          </div>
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
