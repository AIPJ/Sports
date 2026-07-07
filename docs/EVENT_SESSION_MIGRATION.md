# Event Session Model — Migration & Backward Compatibility

## What changed

The flat `Game` entity (one time, one capacity, one price) is supplemented by a hierarchical model:

```
EventSession → EventTimeSlot → EventBatch → Booking / Waitlist
```

| Table | Purpose |
|-------|---------|
| `event_sessions` | Parent event (venue, date, status) |
| `event_time_slots` | Time windows within an event |
| `event_batches` | Admin-defined skill groups — the bookable unit |
| `bookings` | Now supports `EventBatchId` (nullable) alongside legacy `GameId` |
| `waitlists` | Now supports `EventBatchId` (nullable) alongside legacy `GameId` |

## Migration steps (PostgreSQL / production)

1. Apply the EF migration:
   ```bash
   dotnet ef database update --project src/SportsCommunity.Infrastructure --startup-project src/SportsCommunity.API
   ```

2. Existing `games`, `bookings`, and `waitlists` rows are **unchanged**. New columns are nullable.

3. Optional data migration script (manual): for each legacy `Game`, create an `EventSession` + one `EventTimeSlot` + one `EventBatch`, then repoint `bookings.GameId` → `EventBatchId`.

## SQLite (local dev)

`UseSqlite: true` uses `EnsureCreated()` — delete `sportscommunity.db` and restart the API to recreate schema with new tables.

## API routes

All admin routes are versioned under `/api/v1/admin/...`:

| Method | Route |
|--------|-------|
| POST | `/api/v1/admin/events` |
| GET | `/api/v1/admin/events/{id}` |
| PUT | `/api/v1/admin/events/{id}` |
| POST | `/api/v1/admin/events/{id}/publish` |
| POST | `/api/v1/admin/events/{id}/cancel` |
| GET | `/api/v1/admin/events/{id}/full-details` |
| POST | `/api/v1/admin/events/{id}/duplicate` |
| POST | `/api/v1/admin/events/{eventId}/timeslots` |
| PUT | `/api/v1/admin/timeslots/{id}` |
| DELETE | `/api/v1/admin/timeslots/{id}` |
| POST | `/api/v1/admin/timeslots/{timeSlotId}/batches` |
| PUT | `/api/v1/admin/batches/{id}` |
| DELETE | `/api/v1/admin/batches/{id}` |

Member booking (batch-level):

| Method | Route |
|--------|-------|
| POST | `/api/v1/bookings/batch/{batchId}` |
| DELETE | `/api/v1/bookings/{bookingId}` |
| POST | `/api/v1/waitlist/batch/{batchId}` |

Legacy game booking (`POST /api/v1/bookings` with `gameId`) remains for old flat games.

## Backward compatibility

- **`GamesController`** and **`Game` entity** are untouched — existing member game listing and legacy bookings continue to work.
- **`Booking.GameId`** and **`WaitlistEntry.GameId`** remain nullable for legacy data.
- New events use **only** the EventSession hierarchy; members book via `EventBatchId`.
- Member-facing `Games.jsx` / `BookGame.jsx` were **not** redesigned per scope — wire them to batch APIs when ready.

## Example payload

See [docs/events/LPS_PD_VIHAR_EXAMPLE.json](./events/LPS_PD_VIHAR_EXAMPLE.json) for the LPS PD VIHAR 24 June badminton event.

## Admin auth

Admin event APIs require JWT with community admin membership. Log in as `communityadmin@sportscommunity.local` / `Admin@12345` and store the `accessToken` in `localStorage` for the Create Game UI.
