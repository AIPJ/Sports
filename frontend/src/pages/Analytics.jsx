import { REVENUE_TREND, SPORT_BREAKDOWN } from "@/lib/mockData";
import {
  ResponsiveContainer, AreaChart, Area, XAxis, YAxis, Tooltip, CartesianGrid,
  BarChart, Bar, PieChart, Pie, Cell, Legend
} from "recharts";
import { TrendingUp, Users, Wallet, CalendarCheck } from "lucide-react";

const COLORS = ["#14b8a6", "#3b82f6", "#a855f7", "#f59e0b", "#ef4444", "#10b981"];

export default function Analytics() {
  return (
    <div className="p-4 sm:p-6 lg:p-10 space-y-6" data-testid="analytics-page">
      <div>
        <p className="text-label mb-3">Insights</p>
        <h1 className="font-display text-3xl sm:text-4xl font-semibold tracking-tighter">Analytics</h1>
        <p className="text-sm text-muted-foreground mt-2">Last 6 months · Bandra Ballers</p>
      </div>

      {/* KPIs */}
      <div className="grid grid-cols-2 lg:grid-cols-4 gap-4">
        <KPI label="Total revenue" value="₹4.85L" delta="+34%" icon={Wallet} />
        <KPI label="Total bookings" value="1,046" delta="+22%" icon={CalendarCheck} />
        <KPI label="Active members" value="248" delta="+12%" icon={Users} />
        <KPI label="Repeat rate" value="68%" delta="+5pp" icon={TrendingUp} />
      </div>

      {/* Revenue trend */}
      <div className="rounded-lg border border-border bg-card p-5 sm:p-6">
        <div className="flex items-center justify-between mb-4">
          <div>
            <h3 className="font-display font-semibold">Revenue trend</h3>
            <p className="text-xs text-muted-foreground">Last 6 months</p>
          </div>
        </div>
        <div className="h-72">
          <ResponsiveContainer>
            <AreaChart data={REVENUE_TREND} margin={{ top: 10, right: 10, left: 0, bottom: 0 }}>
              <defs>
                <linearGradient id="rev" x1="0" y1="0" x2="0" y2="1">
                  <stop offset="0%" stopColor="#14b8a6" stopOpacity={0.5} />
                  <stop offset="100%" stopColor="#14b8a6" stopOpacity={0} />
                </linearGradient>
              </defs>
              <CartesianGrid strokeDasharray="3 3" stroke="hsl(var(--border))" />
              <XAxis dataKey="month" stroke="hsl(var(--muted-foreground))" fontSize={12} />
              <YAxis stroke="hsl(var(--muted-foreground))" fontSize={12} tickFormatter={(v) => `₹${v / 1000}k`} />
              <Tooltip contentStyle={{ backgroundColor: "hsl(var(--card))", border: "1px solid hsl(var(--border))", borderRadius: 8, fontSize: 12 }} />
              <Area type="monotone" dataKey="revenue" stroke="#14b8a6" strokeWidth={2.5} fill="url(#rev)" />
            </AreaChart>
          </ResponsiveContainer>
        </div>
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Bookings */}
        <div className="lg:col-span-2 rounded-lg border border-border bg-card p-5 sm:p-6">
          <h3 className="font-display font-semibold mb-1">Bookings volume</h3>
          <p className="text-xs text-muted-foreground mb-4">Per month</p>
          <div className="h-64">
            <ResponsiveContainer>
              <BarChart data={REVENUE_TREND}>
                <CartesianGrid strokeDasharray="3 3" stroke="hsl(var(--border))" />
                <XAxis dataKey="month" stroke="hsl(var(--muted-foreground))" fontSize={12} />
                <YAxis stroke="hsl(var(--muted-foreground))" fontSize={12} />
                <Tooltip contentStyle={{ backgroundColor: "hsl(var(--card))", border: "1px solid hsl(var(--border))", borderRadius: 8, fontSize: 12 }} />
                <Bar dataKey="bookings" fill="#3b82f6" radius={[6, 6, 0, 0]} />
              </BarChart>
            </ResponsiveContainer>
          </div>
        </div>

        {/* Sport breakdown */}
        <div className="rounded-lg border border-border bg-card p-5 sm:p-6">
          <h3 className="font-display font-semibold mb-1">Sport mix</h3>
          <p className="text-xs text-muted-foreground mb-4">Share of bookings</p>
          <div className="h-64">
            <ResponsiveContainer>
              <PieChart>
                <Pie data={SPORT_BREAKDOWN} dataKey="value" nameKey="sport" innerRadius={50} outerRadius={80} paddingAngle={2}>
                  {SPORT_BREAKDOWN.map((_, i) => <Cell key={i} fill={COLORS[i % COLORS.length]} />)}
                </Pie>
                <Tooltip contentStyle={{ backgroundColor: "hsl(var(--card))", border: "1px solid hsl(var(--border))", borderRadius: 8, fontSize: 12 }} />
                <Legend wrapperStyle={{ fontSize: 12 }} />
              </PieChart>
            </ResponsiveContainer>
          </div>
        </div>
      </div>

      {/* Engagement table */}
      <div className="rounded-lg border border-border bg-card p-5 sm:p-6">
        <h3 className="font-display font-semibold mb-4">Top performing games</h3>
        <ul className="divide-y divide-border">
          {[
            { t: "Tuesday Night Pickup", b: 64, r: 16000, fill: 100 },
            { t: "5-a-Side Friday Night", b: 58, r: 20300, fill: 100 },
            { t: "Saturday 3v3 Tournament", b: 42, r: 21000, fill: 88 },
            { t: "Sunday Padel Open", b: 36, r: 16200, fill: 75 },
          ].map((row, i) => (
            <li key={i} className="py-3 flex items-center gap-4 text-sm">
              <span className="font-mono text-xs text-muted-foreground w-6">#{i + 1}</span>
              <p className="flex-1 font-medium">{row.t}</p>
              <span className="text-muted-foreground hidden sm:inline">{row.b} bookings</span>
              <span className="font-mono text-muted-foreground hidden md:inline">{row.fill}% fill</span>
              <span className="font-display font-semibold">₹{row.r.toLocaleString()}</span>
            </li>
          ))}
        </ul>
      </div>
    </div>
  );
}

function KPI({ label, value, delta, icon: Icon }) {
  return (
    <div className="rounded-lg border border-border bg-card p-5">
      <div className="flex items-center justify-between mb-3">
        <p className="text-label">{label}</p>
        <Icon className="h-4 w-4 text-teal-500" />
      </div>
      <p className="font-display text-3xl font-semibold tracking-tight">{value}</p>
      <p className="text-xs text-emerald-500 mt-1">{delta} vs prior</p>
    </div>
  );
}
