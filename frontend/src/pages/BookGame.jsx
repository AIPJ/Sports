import { useState } from "react";
import { useParams, useNavigate, Link, Navigate } from "react-router-dom";
import { findGame, findCommunity } from "@/lib/mockData";
import { SportChip } from "@/components/SportIcon";
import { Button } from "@/components/ui/button";
import { Calendar, Clock, MapPin, Users, ArrowLeft, CreditCard, ShieldCheck, CheckCircle2 } from "lucide-react";
import { toast } from "sonner";

export default function BookGame() {
  const { id } = useParams();
  const navigate = useNavigate();
  const game = findGame(id);
  const community = game ? findCommunity(game.communityId) : null;
  const [slots, setSlots] = useState(1);
  const [method, setMethod] = useState("upi");
  const [done, setDone] = useState(false);
  const [loading, setLoading] = useState(false);

  if (!game) return <Navigate to="/games" replace />;
  if (game.booked >= game.capacity) return <Navigate to={`/games/${id}/waitlist`} replace />;

  const subtotal = slots * game.price;
  const fee = Math.round(subtotal * 0.04);
  const total = subtotal + fee;

  const handlePay = () => {
    setLoading(true);
    setTimeout(() => {
      setLoading(false);
      setDone(true);
      toast.success("Booking confirmed (mock payment)");
    }, 1100);
  };

  if (done) return (
    <div className="max-w-xl mx-auto px-4 py-16 text-center" data-testid="booking-confirmed">
      <div className="mx-auto h-16 w-16 rounded-full bg-emerald-500/15 flex items-center justify-center mb-5">
        <CheckCircle2 className="h-8 w-8 text-emerald-500" />
      </div>
      <h1 className="font-display text-3xl sm:text-4xl font-semibold tracking-tighter">You're in.</h1>
      <p className="text-muted-foreground mt-2">Your spot for <span className="text-foreground font-medium">{game.title}</span> is confirmed.</p>
      <div className="rounded-lg border border-border bg-card p-6 mt-8 text-left space-y-2 text-sm">
        <Row label="Booking ID" value={`PD-${Date.now().toString().slice(-6)}`} mono />
        <Row label="Game" value={game.title} />
        <Row label="When" value={`${new Date(game.date).toDateString()} · ${game.time}`} />
        <Row label="Slots" value={String(slots)} />
        <Row label="Total paid" value={`₹${total}`} bold />
      </div>
      <div className="flex gap-2 justify-center mt-6">
        <Link to="/dashboard"><Button data-testid="booking-go-dashboard">Go to my bookings</Button></Link>
        <Link to="/games"><Button variant="outline" data-testid="booking-browse-more">Browse more games</Button></Link>
      </div>
    </div>
  );

  return (
    <div className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 py-10" data-testid="book-game-page">
      <button onClick={() => navigate(-1)} data-testid="booking-back-button" className="text-sm text-muted-foreground hover:text-foreground inline-flex items-center gap-1.5 mb-6">
        <ArrowLeft className="h-4 w-4" /> Back
      </button>
      <div className="grid grid-cols-1 lg:grid-cols-5 gap-6">
        {/* Game details */}
        <div className="lg:col-span-3 space-y-6">
          <div className="rounded-lg border border-border bg-card p-6 space-y-4">
            <SportChip id={game.sport} />
            <h1 className="font-display text-3xl sm:text-4xl font-semibold tracking-tighter leading-tight">{game.title}</h1>
            <p className="text-sm text-muted-foreground">Hosted by <Link to={`/communities/${community.id}`} className="text-foreground font-medium hover:text-teal-500">{community.name}</Link></p>
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 pt-2">
              <Detail icon={Calendar} label="Date" value={new Date(game.date).toLocaleDateString("en-US", { weekday: "long", month: "long", day: "numeric" })} />
              <Detail icon={Clock} label="Time" value={`${game.time} · ${game.duration}min`} />
              <Detail icon={MapPin} label="Venue" value={game.venue} />
              <Detail icon={Users} label="Slots" value={`${game.capacity - game.booked} of ${game.capacity} left`} />
            </div>
          </div>

          <div className="rounded-lg border border-border bg-card p-6 space-y-4">
            <h2 className="font-display text-lg font-semibold">Number of slots</h2>
            <div className="flex items-center gap-3">
              <button data-testid="booking-slots-decrement" onClick={() => setSlots(Math.max(1, slots - 1))} className="h-10 w-10 rounded-md border border-border hover:bg-secondary text-lg">−</button>
              <span className="font-display text-2xl font-semibold w-10 text-center" data-testid="booking-slots-value">{slots}</span>
              <button data-testid="booking-slots-increment" onClick={() => setSlots(Math.min(game.capacity - game.booked, slots + 1))} className="h-10 w-10 rounded-md border border-border hover:bg-secondary text-lg">+</button>
              <span className="text-xs text-muted-foreground ml-2">Max {game.capacity - game.booked}</span>
            </div>
          </div>

          <div className="rounded-lg border border-border bg-card p-6 space-y-4">
            <h2 className="font-display text-lg font-semibold">Payment method <span className="text-xs font-normal text-muted-foreground ml-2">(mock)</span></h2>
            <div className="grid grid-cols-1 sm:grid-cols-3 gap-2">
              {[
                { id: "upi", label: "UPI" }, { id: "card", label: "Card" }, { id: "wallet", label: "Wallet" }
              ].map((m) => (
                <button
                  key={m.id}
                  data-testid={`booking-pm-${m.id}`}
                  onClick={() => setMethod(m.id)}
                  className={`rounded-md border px-4 py-3 text-sm font-medium text-left transition-colors ${
                    method === m.id ? "border-foreground bg-secondary" : "border-border hover:bg-secondary/50"
                  }`}
                >
                  <CreditCard className="h-4 w-4 mb-1.5 text-teal-500" />
                  {m.label}
                </button>
              ))}
            </div>
          </div>
        </div>

        {/* Summary */}
        <aside className="lg:col-span-2">
          <div className="rounded-lg border border-border bg-card p-6 lg:sticky lg:top-24 space-y-4">
            <h2 className="font-display text-lg font-semibold">Price summary</h2>
            <div className="space-y-2 text-sm">
              <Row label={`Slot × ${slots}`} value={`₹${subtotal}`} />
              <Row label="Service fee" value={`₹${fee}`} muted />
              <div className="border-t border-border pt-2 mt-2">
                <Row label="Total" value={`₹${total}`} bold large />
              </div>
            </div>
            <Button data-testid="booking-pay-button" onClick={handlePay} disabled={loading} size="lg" className="w-full bg-foreground text-background hover:bg-foreground/90 h-12">
              {loading ? "Processing..." : `Pay ₹${total} & confirm`}
            </Button>
            <p className="text-xs text-muted-foreground inline-flex items-center gap-1.5 justify-center w-full">
              <ShieldCheck className="h-3 w-3" /> Free cancellation up to 4h before game
            </p>
          </div>
        </aside>
      </div>
    </div>
  );
}

function Detail({ icon: Icon, label, value }) {
  return (
    <div className="rounded-md border border-border bg-card p-3">
      <p className="text-xs text-muted-foreground inline-flex items-center gap-1.5"><Icon className="h-3.5 w-3.5" />{label}</p>
      <p className="text-sm font-medium mt-1">{value}</p>
    </div>
  );
}

function Row({ label, value, mono, bold, muted, large }) {
  return (
    <div className="flex justify-between items-center">
      <span className={`text-muted-foreground ${muted ? "text-xs" : ""}`}>{label}</span>
      <span className={`${mono ? "font-mono text-xs" : ""} ${bold ? "font-display font-semibold" : ""} ${large ? "text-xl" : ""}`}>{value}</span>
    </div>
  );
}
