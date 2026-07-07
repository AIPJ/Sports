import { useEffect, useMemo, useState } from "react";
import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Table, TableHeader, TableRow, TableHead, TableBody, TableCell } from "@/components/ui/table";
import { Search, Download, Mail } from "lucide-react";
import { toast } from "sonner";
import { adminBookingsApi } from "@/lib/api/adminBookings";
import { mapAdminBookingToRow } from "@/lib/mappers";

const FILTERS = [
  { id: "all", label: "All" },
  { id: "confirmed", label: "Confirmed" },
  { id: "waitlisted", label: "Waitlist" },
  { id: "cancelled", label: "Cancelled" },
];

export default function BookingManagement() {
  const [filter, setFilter] = useState("all");
  const [q, setQ] = useState("");
  const [rows, setRows] = useState([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    setLoading(true);
    const status = filter === "all" ? undefined : filter;
    adminBookingsApi
      .list({ status, pageSize: 200 })
      .then((data) => setRows((data || []).map(mapAdminBookingToRow)))
      .catch((e) => toast.error(e.message || "Failed to load bookings"))
      .finally(() => setLoading(false));
  }, [filter]);

  const filtered = useMemo(() => {
    const needle = q.trim().toLowerCase();
    if (!needle) return rows;
    return rows.filter(
      (r) =>
        r.member?.toLowerCase().includes(needle) ||
        r.title?.toLowerCase().includes(needle) ||
        r.phone?.includes(needle)
    );
  }, [rows, q]);

  return (
    <div className="p-4 sm:p-6 lg:p-10 space-y-6" data-testid="booking-management-page">
      <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-4">
        <div>
          <p className="text-label mb-3">Bookings</p>
          <h1 className="font-display text-3xl sm:text-4xl font-semibold tracking-tighter">Manage bookings</h1>
          <p className="text-sm text-muted-foreground mt-2">Bookings for your community&apos;s games only.</p>
        </div>
        <div className="flex gap-2">
          <Button data-testid="bm-export" variant="outline" onClick={() => toast.info("Export will be available soon.")}>
            <Download className="h-4 w-4" /> Export
          </Button>
          <Button data-testid="bm-email-all" onClick={() => toast.info("Bulk email will be available soon.")} className="bg-foreground text-background hover:bg-foreground/90">
            <Mail className="h-4 w-4" /> Email all
          </Button>
        </div>
      </div>

      <div className="flex flex-col sm:flex-row gap-3 sm:items-center sm:justify-between">
        <div className="flex gap-1 flex-wrap">
          {FILTERS.map((f) => (
            <button
              key={f.id}
              onClick={() => setFilter(f.id)}
              className={`px-3 py-1.5 text-xs font-medium rounded-full border transition-colors ${
                filter === f.id ? "bg-secondary border-border text-foreground" : "border-transparent text-muted-foreground hover:bg-secondary/50"
              }`}
            >
              {f.label}
            </button>
          ))}
        </div>
        <div className="relative w-full sm:w-64">
          <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
          <Input
            data-testid="bm-search"
            placeholder="Search bookings..."
            value={q}
            onChange={(e) => setQ(e.target.value)}
            className="pl-9"
          />
        </div>
      </div>

      <div className="rounded-lg border border-border bg-card overflow-hidden">
        <Table>
          <TableHeader>
            <TableRow>
              <TableHead>Member</TableHead>
              <TableHead>Game</TableHead>
              <TableHead>Date</TableHead>
              <TableHead>Amount</TableHead>
              <TableHead>Status</TableHead>
            </TableRow>
          </TableHeader>
          <TableBody>
            {loading ? (
              <TableRow>
                <TableCell colSpan={5} className="text-center py-12 text-muted-foreground">
                  Loading bookings...
                </TableCell>
              </TableRow>
            ) : filtered.length === 0 ? (
              <TableRow>
                <TableCell colSpan={5} className="text-center py-12 text-muted-foreground">
                  No bookings to show yet. Bookings will appear here once players register for your games.
                </TableCell>
              </TableRow>
            ) : (
              filtered.map((row) => (
                <TableRow key={row.id}>
                  <TableCell>
                    <p className="font-medium">{row.member}</p>
                    {row.phone && <p className="text-xs text-muted-foreground">{row.phone}</p>}
                  </TableCell>
                  <TableCell>
                    <p className="font-medium">{row.title}</p>
                    <p className="text-xs text-muted-foreground">{row.venue}</p>
                  </TableCell>
                  <TableCell>
                    <p>{row.date}</p>
                    <p className="text-xs text-muted-foreground">{row.time}</p>
                  </TableCell>
                  <TableCell>₹{row.amount}</TableCell>
                  <TableCell>
                    <Badge variant="outline" className="capitalize">{row.status}</Badge>
                  </TableCell>
                </TableRow>
              ))
            )}
          </TableBody>
        </Table>
      </div>
    </div>
  );
}
