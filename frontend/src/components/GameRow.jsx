import { Link } from "react-router-dom";
import { Calendar, Clock, MapPin, Users } from "lucide-react";
import { SportChip } from "./SportIcon";
import { Progress } from "./ui/progress";
import { Badge } from "./ui/badge";

export const GameRow = ({ g }) => {
  const fillPct = g.capacity > 0 ? Math.round((g.booked / g.capacity) * 100) : 0;
  const isFull = g.booked >= g.capacity || g.status === "Full";
  const link = g.eventBatchId
    ? isFull
      ? `/batches/${g.eventBatchId}/waitlist`
      : `/batches/${g.eventBatchId}/book`
    : isFull
      ? `/games/${g.id}/waitlist`
      : `/games/${g.id}/book`;

  return (
    <Link
      to={link}
      data-testid={`game-row-${g.id}`}
      className="group block rounded-lg border border-border bg-card p-5 transition-all hover:border-foreground/20 hover:shadow-md"
    >
      <div className="flex flex-col md:flex-row md:items-center gap-4">
        <div className="flex-1 space-y-2">
          <div className="flex items-center gap-2 flex-wrap">
            <SportChip id={g.sport} />
            {g.skill && <Badge variant="outline" className="text-xs">{g.skill}</Badge>}
            {isFull && <Badge className="bg-amber-500/15 text-amber-600 dark:text-amber-400 border-amber-500/30 hover:bg-amber-500/15">Waitlist</Badge>}
          </div>
          <h3 className="font-display font-semibold text-lg leading-tight">{g.title}</h3>
          {g.communityName && <p className="text-xs text-muted-foreground">{g.communityName}</p>}
          <div className="flex flex-wrap items-center gap-x-4 gap-y-1 text-xs text-muted-foreground pt-1">
            <span className="inline-flex items-center gap-1">
              <Calendar className="h-3.5 w-3.5" />
              {new Date(g.date).toLocaleDateString("en-US", { weekday: "short", month: "short", day: "numeric" })}
            </span>
            {g.time && (
              <span className="inline-flex items-center gap-1">
                <Clock className="h-3.5 w-3.5" />
                {g.time}{g.duration ? ` · ${g.duration}min` : ""}
              </span>
            )}
            <span className="inline-flex items-center gap-1">
              <MapPin className="h-3.5 w-3.5" />
              {g.venue}
              {g.distanceKm != null && <span className="text-teal-600 dark:text-teal-400">· {g.distanceKm} km</span>}
            </span>
          </div>
        </div>
        <div className="md:w-64 space-y-2">
          <div className="flex items-center justify-between text-xs">
            <span className="inline-flex items-center gap-1 text-muted-foreground">
              <Users className="h-3 w-3" />{g.booked}/{g.capacity}
            </span>
            <span className="font-mono text-muted-foreground">{fillPct}%</span>
          </div>
          <Progress value={fillPct} className="h-1.5" />
          <div className="flex items-center justify-between pt-1">
            <span className="font-display text-2xl font-semibold">
              {g.price === 0 ? <span className="text-teal-500">Free</span> : <>₹{g.price}</>}
            </span>
            <span className="text-xs font-medium group-hover:text-teal-500 transition-colors">
              {isFull ? "Join waitlist →" : "Book →"}
            </span>
          </div>
        </div>
      </div>
    </Link>
  );
};
