export const SPORTS = [
  { id: "football", name: "Football", icon: "🏈" },
  { id: "basketball", name: "Basketball", icon: "🏀" },
  { id: "tennis", name: "Tennis", icon: "🎾" },
  { id: "cricket", name: "Cricket", icon: "🏏" },
  { id: "badminton", name: "Badminton", icon: "🏸" },
  { id: "volleyball", name: "Volleyball", icon: "🏐" },
  { id: "pickleball", name: "Pickleball", icon: "🎯" },
  { id: "other", name: "Other", icon: "⚽" },
];

export function findSport(id) {
  if (!id) return null;
  const key = String(id).toLowerCase();
  return SPORTS.find((s) => s.id === key) || SPORTS.find((s) => s.id === "other");
}

export function sportTypeToId(sportType) {
  return sportType?.toLowerCase() || "other";
}
