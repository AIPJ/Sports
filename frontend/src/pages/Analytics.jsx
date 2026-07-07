import { TrendingUp, Users, Wallet, CalendarCheck } from "lucide-react";

export default function Analytics() {
  return (
    <div className="p-4 sm:p-6 lg:p-10 space-y-6" data-testid="analytics-page">
      <div>
        <p className="text-label mb-3">Insights</p>
        <h1 className="font-display text-3xl sm:text-4xl font-semibold tracking-tighter">Analytics</h1>
        <p className="text-sm text-muted-foreground mt-2">Revenue and attendance insights for your community.</p>
      </div>

      <div className="grid grid-cols-2 lg:grid-cols-4 gap-4">
        <KPI label="Total revenue" value="—" icon={Wallet} />
        <KPI label="Total bookings" value="—" icon={CalendarCheck} />
        <KPI label="Active members" value="—" icon={Users} />
        <KPI label="Repeat rate" value="—" icon={TrendingUp} />
      </div>

      <div className="rounded-lg border border-border bg-card p-8 text-center">
        <p className="font-display text-lg font-semibold mb-2">Analytics coming soon</p>
        <p className="text-sm text-muted-foreground max-w-md mx-auto">
          Charts for revenue trends, sport breakdown, and attendance will appear here once your community has booking activity.
        </p>
      </div>
    </div>
  );
}

function KPI({ label, value, icon: Icon }) {
  return (
    <div className="rounded-lg border border-border bg-card p-5">
      <div className="flex items-center justify-between mb-3">
        <p className="text-label">{label}</p>
        <Icon className="h-4 w-4 text-muted-foreground" />
      </div>
      <p className="font-display text-3xl font-semibold tracking-tight">{value}</p>
    </div>
  );
}
