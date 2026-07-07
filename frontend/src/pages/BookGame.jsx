import { useEffect, useState } from "react";
import { useParams, useNavigate, Navigate } from "react-router-dom";
import { useAuth } from "@/context/AuthContext";
import { gamesApi } from "@/lib/api/games";
import { bookingsApi } from "@/lib/api/bookings";
import { paymentsApi } from "@/lib/api/payments";
import { openCashfreeCheckout } from "@/lib/cashfreeCheckout";
import { mapGameToRow } from "@/lib/mappers";
import { SportChip } from "@/components/SportIcon";
import { Button } from "@/components/ui/button";
import { Calendar, Clock, MapPin, Users, ArrowLeft, ShieldCheck } from "lucide-react";
import { toast } from "sonner";

export default function BookGame() {
  const { id } = useParams();
  const navigate = useNavigate();
  const { isAuthenticated } = useAuth();
  const [game, setGame] = useState(null);
  const [loading, setLoading] = useState(true);
  const [paying, setPaying] = useState(false);

  useEffect(() => {
    gamesApi
      .getById(id)
      .then((g) => setGame(mapGameToRow(g)))
      .catch(() => setGame(null))
      .finally(() => setLoading(false));
  }, [id]);

  if (!isAuthenticated) {
    return <Navigate to="/login" state={{ from: `/games/${id}/book` }} replace />;
  }

  if (loading) {
    return <div className="max-w-xl mx-auto px-4 py-16 text-center text-muted-foreground">Loading game...</div>;
  }

  if (!game) return <Navigate to="/games" replace />;
  if (game.booked >= game.capacity) return <Navigate to={`/games/${id}/waitlist`} replace />;

  const fee = Math.round(game.price * 0.04);
  const total = game.price + fee;

  const handlePay = async () => {
    setPaying(true);
    try {
      const booking = await bookingsApi.createForGame(id);
      const order = await paymentsApi.createOrder(booking.id);
      if (order.gateway === "Cashfree" && order.paymentSessionId) {
        if (order.paymentSessionId.startsWith("session_mock_")) {
          toast.error("Cashfree is not configured on the server.");
          return;
        }
        await openCashfreeCheckout({ paymentSessionId: order.paymentSessionId, mode: order.mode || "sandbox" });
      } else {
        toast.error("Payment could not be started.");
      }
    } catch (err) {
      toast.error(err.message || "Booking failed");
    } finally {
      setPaying(false);
    }
  };

  return (
    <div className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 py-10" data-testid="book-game-page">
      <button onClick={() => navigate(-1)} className="text-sm text-muted-foreground hover:text-foreground inline-flex items-center gap-1.5 mb-6">
        <ArrowLeft className="h-4 w-4" /> Back
      </button>
      <div className="grid grid-cols-1 lg:grid-cols-5 gap-6">
        <div className="lg:col-span-3 space-y-6">
          <div className="rounded-lg border border-border bg-card p-6 space-y-4">
            <SportChip id={game.sport} />
            <h1 className="font-display text-3xl font-semibold tracking-tight">{game.title}</h1>
            {game.communityName && <p className="text-sm text-muted-foreground">Hosted by {game.communityName}</p>}
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 pt-2">
              <Detail icon={Calendar} label="Date" value={new Date(game.date).toLocaleDateString()} />
              <Detail icon={Clock} label="Time" value={`${game.time} · ${game.duration}min`} />
              <Detail icon={MapPin} label="Venue" value={game.venue} />
              <Detail icon={Users} label="Slots" value={`${game.capacity - game.booked} of ${game.capacity} left`} />
            </div>
          </div>
        </div>
        <aside className="lg:col-span-2">
          <div className="rounded-lg border border-border bg-card p-6 lg:sticky lg:top-24 space-y-4">
            <h2 className="font-display text-lg font-semibold">Price summary</h2>
            <div className="space-y-2 text-sm">
              <Row label="Slot fee" value={`₹${game.price}`} />
              <Row label="Service fee (4%)" value={`₹${fee}`} muted />
              <div className="border-t border-border pt-2 mt-2">
                <Row label="Total" value={`₹${total}`} bold large />
              </div>
            </div>
            <Button data-testid="booking-pay-button" onClick={handlePay} disabled={paying} size="lg" className="w-full bg-foreground text-background hover:bg-foreground/90 h-12">
              {paying ? "Redirecting to Cashfree..." : `Pay ₹${total} & confirm`}
            </Button>
            <p className="text-xs text-muted-foreground inline-flex items-center gap-1.5 justify-center w-full">
              <ShieldCheck className="h-3 w-3" /> UPI & cards via Cashfree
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

function Row({ label, value, bold, muted, large }) {
  return (
    <div className="flex justify-between items-center">
      <span className={`text-muted-foreground ${muted ? "text-xs" : ""}`}>{label}</span>
      <span className={`${bold ? "font-display font-semibold" : ""} ${large ? "text-xl" : ""}`}>{value}</span>
    </div>
  );
}
