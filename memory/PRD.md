# PlayDistrict — PRD

## Original Problem Statement
Design a modern SaaS platform called PlayDistrict for two user types: Community Admins (create games, manage bookings) and Sports Members (discover communities, join games, pay online, join waitlists). Must include: Landing, Mobile OTP Login, Community Listing, Community Details, Game Listing, Game Booking, Waitlist, Member Dashboard, Admin Dashboard, Create Game Form, Booking Management, Analytics. Style: modern SaaS, mobile-first, sports-themed, light/dark mode, similar to Hudle/Airbnb/Stripe/Linear.

## User Choices (Feb 2026)
- UI-only prototype with mock data
- Mock OTP login (any 6-digit code works)
- Mock payment flow (no real payment provider)
- Theme: Premium — deep navy/teal with crisp accents (Linear/Stripe vibe)
- Rich seeded demo data (6 communities, 7 games, 7 bookings)

## Architecture
- **Frontend only** (React 19, react-router-dom v7, TailwindCSS, shadcn/ui, recharts, lucide-react, sonner, next-themes)
- No backend used (mock data lives in `/app/frontend/src/lib/mockData.js`)
- Default theme: **dark**. Both light and dark are fully styled via CSS variables.
- Fonts: **Outfit** (display/headings) + **Plus Jakarta Sans** (body) via Google Fonts

## Core Personas
1. **Community Admin** — creates games, manages bookings/refunds, sees analytics
2. **Sports Member** — discovers communities, books games, joins waitlists

## Implemented (2026-02-23)
- ✅ Landing Page (`/`) — hero, sport chips strip, 6-feature bento, featured communities, testimonials, CTA
- ✅ Mobile OTP Login (`/login`) — 3-step state machine (role → phone → OTP) with mock verification
- ✅ Community Listing (`/communities`) — search + sport filter chips
- ✅ Community Details (`/communities/:id`) — hero banner, about, upcoming games, admin sidebar, quick stats
- ✅ Game Listing (`/games`) — search, sport filters, full-game toggle, sorted by start time
- ✅ Game Booking (`/games/:id/book`) — slot picker, payment method, price summary with 4% fee, mock pay → confirmation
- ✅ Waitlist Screen (`/games/:id/waitlist`) — queue avatars, position indicator, Join action
- ✅ Member Dashboard (`/dashboard`) — 4 stat cards, upcoming bookings, history, favorites, profile
- ✅ Admin Dashboard (`/admin`) — 4 KPIs, today's games, recent activity, quick actions
- ✅ Create Game Form (`/admin/games/new`) — full form, calendar popover, waitlist + recurring toggles
- ✅ Booking Management (`/admin/bookings`) — filter chips with counts, search, action dropdown
- ✅ Analytics (`/admin/analytics`) — area, bar, pie charts (recharts), top games table
- ✅ Theme toggle (light/dark), mobile-first responsive, 100% testing pass

## Backlog / Next
### P0
- Real auth (JWT or Emergent Google Auth) + persisted accounts
- MongoDB-backed communities/games/bookings CRUD
- Real Stripe / Razorpay payment integration

### P1
- Map view on Community Listing (Mapbox / Google Maps)
- Push notifications for waitlist promotion
- Recurring games auto-publisher (cron job)
- Refund workflow with audit trail

### P2
- Reviews & ratings on games
- Skill-based matchmaking
- Community-level chat / announcements
- Stripe Connect for community payouts
