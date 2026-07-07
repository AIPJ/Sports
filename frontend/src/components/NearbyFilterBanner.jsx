import { Link } from "react-router-dom";
import { MapPin } from "lucide-react";

export function NearbyFilterBanner({ pincode, radiusKm = 10 }) {
  if (!pincode) return null;

  return (
    <div className="mb-6 rounded-lg border border-teal-500/30 bg-teal-500/10 px-4 py-3 text-sm flex flex-col sm:flex-row sm:items-center sm:justify-between gap-2">
      <p className="inline-flex items-center gap-2 text-teal-800 dark:text-teal-200">
        <MapPin className="h-4 w-4 shrink-0" />
        Showing results within {radiusKm} km of pincode <span className="font-mono font-semibold">{pincode}</span>
      </p>
      <Link to="/profile" className="text-xs font-medium underline text-teal-700 dark:text-teal-300 shrink-0">
        Update location
      </Link>
    </div>
  );
}
