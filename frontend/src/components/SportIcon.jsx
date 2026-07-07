import { findSport } from "@/lib/constants/sports";

export const SportIcon = ({ id, className = "" }) => {
  const s = findSport(id);
  if (!s) return null;
  return <span className={className} aria-hidden>{s.icon}</span>;
};

export const SportChip = ({ id }) => {
  const s = findSport(id);
  if (!s) return null;
  return (
    <span className="sport-chip" data-testid={`sport-chip-${id}`}>
      <span aria-hidden>{s.icon}</span>
      {s.name}
    </span>
  );
};
