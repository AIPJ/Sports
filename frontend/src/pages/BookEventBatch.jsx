import { useEffect, useState } from "react";
import { useParams, useNavigate, Link, Navigate } from "react-router-dom";
import { useAuth } from "@/context/AuthContext";
import { eventsApi } from "@/lib/api/events";
import { bookingsApi } from "@/lib/api/bookings";
import { paymentsApi } from "@/lib/api/payments";
import { openCashfreeCheckout } from "@/lib/cashfreeCheckout";
import { SportChip } from "@/components/SportIcon";
import { Button } from "@/components/ui/button";
import { Calendar, Clock, MapPin, Users, ArrowLeft, CreditCard, ShieldCheck, Smartphone } from "lucide-react";
import { toast } from "sonner";

export default function BookEventBatch() {
  const { batchId } = useParams();
  const navigate = useNavigate();
  const { isAuthenticated } = useAuth();
  const [batch, setBatch] = useState(null);
  const [loading, setLoading] = useState(true);
  const [paying, setPaying] = useState(false);

  useEffect(() => {
    eventsApi
      .getBatchDetails(batchId)
      .then(setBatch)
      .catch((err) => toast.error(err.message || "Failed to load slot"))
      .finally(() => setLoading(false));
  }, [batchId]);

  if (!isAuthenticated) {
    return <Navigate to="/login" state={{ from: `/batches/${batchId}/book` }} replace />;
  }

  if (loading) {
    return (
      <div className="max-w-xl mx-auto px-4 py-16 text-center text-muted-foreground">
        Loading slot details...
      </div>
    );
  }

  if (!batch) {
    return <Navigate to="/games" replace />;
  }

  if (batch.availableSlots <= 0) {
    return <Navigate to={`/batches/${batchId}/waitlist`} replace />;
  }

  const subtotal = batch.pricePerPlayer;
  const fee = Math.round(subtotal * 0.04);
  const total = subtotal + fee;

  const handlePay = async () => {
    setPaying(true);
    try {
      const booking = await bookingsApi.createForBatch(batchId);
      const order = await paymentsApi.createOrder(booking.id);

      if (order.gateway === "Cashfree" && order.paymentSessionId) {
        if (order.paymentSessionId.startsWith("session_mock_")) {
          toast.error("Cashfree is not configured on the server. Add ClientId and ClientSecret, then restart the API.");
          return;
        }
        await openCashfreeCheckout({
          paymentSessionId: order.paymentSessionId,
          mode: order.mode || "sandbox",
        });
      } else {
        toast.error("Cashfree checkout is not configured for this order.");
      }
    } catch (err) {
      toast.error(err.message || "Payment could not be started");
    } finally {
      setPaying(false);
    }
  };

  return (
    <div className="max-w-5xl mx-auto px-4 sm:px-6 lg:px-8 py-10" data-testid="book-batch-page">
      <button
        onClick={() => navigate(-1)}
        className="text-sm text-muted-foreground hover:text-foreground inline-flex items-center gap-1.5 mb-6"
      >
        <ArrowLeft className="h-4 w-4" /> Back
      </button>

      <div className="grid grid-cols-1 lg:grid-cols-5 gap-6">
        <div className="lg:col-span-3 space-y-6">
          <div className="rounded-lg border border-border bg-card p-6 space-y-4">
            <SportChip id={batch.sportType?.toLowerCase()} />
            <h1 className="font-display text-3xl font-semibold tracking-tight">{batch.eventTitle}</h1>
            <p className="text-sm text-muted-foreground">
              {batch.batchName} · {batch.skillLevel} · {batch.communityName}
            </p>
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-3 pt-2">
              <Detail icon={Calendar} label="Date" value={batch.eventDate} />
              <Detail icon={Clock} label="Time" value={`${batch.startTime?.slice(0, 5)} – ${batch.endTime?.slice(0, 5)}`} />
              <Detail icon={MapPin} label="Venue" value={`${batch.venueName}, ${batch.city}`} />
              <Detail icon={Users} label="Slots left" value={`${batch.availableSlots} of ${batch.maxSlots}`} />
            </div>
          </div>

          <div className="rounded-lg border border-border bg-card p-6 space-y-4">
            <h2 className="font-display text-lg font-semibold">Payment via Cashfree</h2>
            <p className="text-sm text-muted-foreground">
              Pay securely with UPI, debit card, credit card, or net banking on Cashfree&apos;s hosted checkout.
            </p>
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-2">
              <div className="rounded-md border border-teal-500/40 bg-teal-500/5 px-4 py-3 text-sm">
                <Smartphone className="h-4 w-4 mb-1.5 text-teal-500" />
                UPI (GPay, PhonePe, Paytm)
              </div>
              <div className="rounded-md border border-teal-500/40 bg-teal-500/5 px-4 py-3 text-sm">
                <CreditCard className="h-4 w-4 mb-1.5 text-teal-500" />
                Debit &amp; credit cards
              </div>
            </div>
          </div>
        </div>

        <aside className="lg:col-span-2">
          <div className="rounded-lg border border-border bg-card p-6 lg:sticky lg:top-24 space-y-4">
            <h2 className="font-display text-lg font-semibold">Price summary</h2>
            <div className="space-y-2 text-sm">
              <Row label="Slot fee" value={`₹${subtotal}`} />
              <Row label="Service fee (4%)" value={`₹${fee}`} muted />
              <div className="border-t border-border pt-2 mt-2">
                <Row label="Total" value={`₹${total}`} bold large />
              </div>
            </div>
            <Button
              onClick={handlePay}
              disabled={paying}
              size="lg"
              className="w-full bg-foreground text-background hover:bg-foreground/90 h-12"
              data-testid="batch-pay-button"
            >
              {paying ? "Redirecting to Cashfree..." : `Pay ₹${total} & join slot`}
            </Button>
            <p className="text-xs text-muted-foreground inline-flex items-center gap-1.5 justify-center w-full">
              <ShieldCheck className="h-3 w-3" /> Secured by Cashfree Payments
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
      <p className="text-xs text-muted-foreground inline-flex items-center gap-1.5">
        <Icon className="h-3.5 w-3.5" />
        {label}
      </p>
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
