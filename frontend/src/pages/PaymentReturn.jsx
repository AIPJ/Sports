import { useEffect, useState } from "react";
import { Link, useSearchParams } from "react-router-dom";
import { paymentsApi } from "@/lib/api/payments";
import { Button } from "@/components/ui/button";
import { CheckCircle2, XCircle, Loader2 } from "lucide-react";

export default function PaymentReturn() {
  const [params] = useSearchParams();
  const orderId = params.get("order_id");
  const [status, setStatus] = useState("loading");
  const [message, setMessage] = useState("");

  useEffect(() => {
    if (!orderId) {
      setStatus("error");
      setMessage("Missing payment reference.");
      return;
    }

    paymentsApi
      .confirmCashfree(orderId)
      .then(() => {
        setStatus("success");
        setMessage("Your slot is confirmed. Payment received successfully.");
      })
      .catch((err) => {
        setStatus("error");
        setMessage(err.message || "We could not confirm your payment. Contact support if amount was deducted.");
      });
  }, [orderId]);

  return (
    <div className="max-w-xl mx-auto px-4 py-16 text-center" data-testid="payment-return-page">
      {status === "loading" && (
        <>
          <Loader2 className="h-12 w-12 mx-auto animate-spin text-teal-500 mb-4" />
          <h1 className="font-display text-2xl font-semibold">Confirming payment...</h1>
          <p className="text-muted-foreground mt-2">Please wait while we verify with Cashfree.</p>
        </>
      )}
      {status === "success" && (
        <>
          <div className="mx-auto h-16 w-16 rounded-full bg-emerald-500/15 flex items-center justify-center mb-5">
            <CheckCircle2 className="h-8 w-8 text-emerald-500" />
          </div>
          <h1 className="font-display text-3xl font-semibold">Payment successful</h1>
          <p className="text-muted-foreground mt-2">{message}</p>
          {orderId && <p className="text-xs font-mono text-muted-foreground mt-4">Order: {orderId}</p>}
          <div className="flex gap-2 justify-center mt-8">
            <Link to="/dashboard">
              <Button>My bookings</Button>
            </Link>
            <Link to="/games">
              <Button variant="outline">Browse more games</Button>
            </Link>
          </div>
        </>
      )}
      {status === "error" && (
        <>
          <div className="mx-auto h-16 w-16 rounded-full bg-red-500/15 flex items-center justify-center mb-5">
            <XCircle className="h-8 w-8 text-red-500" />
          </div>
          <h1 className="font-display text-3xl font-semibold">Payment not confirmed</h1>
          <p className="text-muted-foreground mt-2">{message}</p>
          <Link to="/games" className="inline-block mt-8">
            <Button variant="outline">Back to games</Button>
          </Link>
        </>
      )}
    </div>
  );
}
