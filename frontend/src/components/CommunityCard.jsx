import { Link } from "react-router-dom";
import { MapPin, Users, Star } from "lucide-react";
import { SportChip } from "./SportIcon";

export const CommunityCard = ({ c }) => (
  <Link
    to={`/communities/${c.id}`}
    data-testid={`community-card-${c.id}`}
    className="group block rounded-lg border border-border bg-card overflow-hidden transition-all hover:-translate-y-0.5 hover:shadow-lg hover:border-foreground/20"
  >
    <div className="relative aspect-[4/3] overflow-hidden">
      <img src={c.image} alt={c.name} className="h-full w-full object-cover transition-transform duration-500 group-hover:scale-105" />
      <div className="absolute top-3 left-3"><SportChip id={c.sport} /></div>
      {c.rating != null && (
        <div className="absolute top-3 right-3 inline-flex items-center gap-1 rounded-full bg-background/80 backdrop-blur px-2 py-1 text-xs font-semibold">
          <Star className="h-3 w-3 fill-amber-400 text-amber-400" />
          {c.rating}
        </div>
      )}
    </div>
    <div className="p-5 space-y-3">
      <div>
        <h3 className="font-display font-semibold text-lg leading-tight">{c.name}</h3>
        <p className="text-xs text-muted-foreground inline-flex items-center gap-1 mt-1">
          <MapPin className="h-3 w-3" />
          {c.location}
          {c.distanceKm != null && <span className="text-teal-600 dark:text-teal-400">· {c.distanceKm} km away</span>}
        </p>
      </div>
      <p className="text-sm text-muted-foreground line-clamp-2">{c.bio}</p>
      <div className="flex items-center justify-between pt-2 border-t border-border">
        <span className="inline-flex items-center gap-1.5 text-xs text-muted-foreground">
          <Users className="h-3.5 w-3.5" /> {c.members} members
        </span>
        <span className="text-xs font-medium text-foreground group-hover:text-teal-500 transition-colors">View →</span>
      </div>
    </div>
  </Link>
);
