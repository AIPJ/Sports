import { Wallet, Info } from "lucide-react";

export default function PlatformCollections() {
  return (
    <div className="p-4 sm:p-6 lg:p-10 space-y-6" data-testid="platform-collections">
      <div>
        <p className="text-label">Platform Master</p>
        <h1 className="font-display text-3xl font-semibold tracking-tighter">Collections</h1>
        <p className="text-sm text-muted-foreground mt-2">Platform-wide payment and revenue overview across all communities.</p>
      </div>
      <div className="rounded-lg border border-dashed border-border bg-card/40 p-12 text-center max-w-2xl">
        <Wallet className="h-10 w-10 mx-auto text-muted-foreground mb-4" />
        <p className="font-display text-xl font-semibold">Collections dashboard</p>
        <p className="text-sm text-muted-foreground mt-2">
          Aggregated Razorpay payments per community will be listed here. Individual community payment details are available under each community's Collections tab.
        </p>
        <p className="text-xs text-muted-foreground mt-4 inline-flex items-center gap-1.5">
          <Info className="h-3.5 w-3.5" /> Payment APIs are integrated — listing endpoint coming next.
        </p>
      </div>
    </div>
  );
}
