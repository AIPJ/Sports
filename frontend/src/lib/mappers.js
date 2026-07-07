const SPORT_IMAGES = {
  badminton: "https://images.unsplash.com/photo-1626224583764-f87db24ac4ea?w=800&q=80",
  cricket: "https://images.unsplash.com/photo-1531415071318-de3fd45b8100?w=800&q=80",
  football: "https://images.unsplash.com/photo-1551958219-acbc608c6377?w=800&q=80",
  basketball: "https://images.unsplash.com/photo-1546519638-68e109498ffc?w=800&q=80",
  tennis: "https://images.unsplash.com/photo-1554068865-24cecd4e24de?w=800&q=80",
  volleyball: "https://images.unsplash.com/photo-1612872087720-bb876e2e67d1?w=800&q=80",
  pickleball: "https://images.unsplash.com/photo-1622163642998-1ea32af0a8e2?w=800&q=80",
  other: "https://images.unsplash.com/photo-1517649763962-0c62306601b7?w=800&q=80",
};

export function mapCommunityToCard(community) {
  const sport = community.sportType?.toLowerCase() || "other";
  return {
    id: community.id,
    name: community.name,
    location: [community.city, community.address].filter(Boolean).join(" · "),
    sport,
    members: community.memberCount ?? 0,
    bio: community.description || "",
    image: community.logoUrl || SPORT_IMAGES[sport] || SPORT_IMAGES.other,
    distanceKm: community.distanceKm ?? null,
  };
}

export function mapGameToRow(game) {
  const booked = (game.totalSlots ?? 0) - (game.availableSlots ?? 0);
  const start = game.startTime?.slice?.(0, 5) || game.startTime || "";
  const end = game.endTime?.slice?.(0, 5) || game.endTime || "";
  let duration = 60;
  if (start && end) {
    const [sh, sm] = start.split(":").map(Number);
    const [eh, em] = end.split(":").map(Number);
    duration = Math.max(30, (eh * 60 + em) - (sh * 60 + sm));
  }
  return {
    id: game.id,
    communityId: game.communityId,
    communityName: game.communityName,
    title: game.title,
    sport: game.sportType?.toLowerCase() || "other",
    date: game.gameDate,
    time: start,
    duration,
    venue: game.venue,
    booked,
    capacity: game.totalSlots,
    price: game.pricePerPlayer,
    skill: "Open",
    status: game.status,
    distanceKm: game.distanceKm ?? null,
  };
}

export function mapAdminEventToRow(event) {
  return {
    id: event.id,
    communityId: event.communityId,
    title: event.title,
    sport: event.sportType?.toLowerCase() || "other",
    date: event.eventDate,
    time: event.startTime?.slice?.(0, 5) || event.startTime || "",
    venue: event.venueName,
    booked: event.bookedCount ?? 0,
    capacity: event.capacity ?? 0,
    status: event.status,
  };
}

export function mapAdminBookingToRow(booking) {
  return {
    id: booking.id,
    member: booking.memberName,
    phone: booking.memberPhone,
    title: booking.title,
    date: booking.gameDate,
    time: booking.startTime?.slice?.(0, 5) || booking.startTime,
    venue: booking.venue,
    amount: booking.amount,
    status: booking.status?.toLowerCase(),
  };
}

export function mapBookingToCard(booking) {
  return {
    id: booking.id,
    title: booking.title,
    venue: booking.venue,
    date: booking.gameDate,
    time: booking.startTime?.slice?.(0, 5) || booking.startTime,
    amount: booking.amount,
    status: booking.status?.toLowerCase(),
    eventBatchId: booking.eventBatchId,
    gameId: booking.gameId,
  };
}
