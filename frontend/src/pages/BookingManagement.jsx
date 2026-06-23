import { useState, useMemo } from "react";
import { BOOKINGS, findGame, findCommunity } from "@/lib/mockData";
import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Table, TableHeader, TableRow, TableHead, TableBody, TableCell } from "@/components/ui/table";
import { DropdownMenu, DropdownMenuTrigger, DropdownMenuContent, DropdownMenuItem, DropdownMenuSeparator } from "@/components/ui/dropdown-menu";
import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import { Search, MoreHorizontal, Download, Mail } from "lucide-react";
import { toast } from "sonner";

const FILTERS = [
  { id: "all", label: "All" },
  { id: "confirmed", label: "Confirmed" },
  { id: "waitlist", label: "Waitlist" },
  { id: "cancelled", label: "Cancelled" },
];

export default function BookingManagement() {
  const [filter, setFilter] = useState("all");
  const [q, setQ] = useState("");

  const rows = useMemo(() => BOOKINGS.filter((b) => {
    const f = filter === "all" || b.status === filter;
    const g = findGame(b.gameId);
    const text = (b.member + " " + (g?.title || "")).toLowerCase();
    return f && (!q || text.includes(q.toLowerCase()));
  }), [filter, q]);

  const counts = {
    all: BOOKINGS.length,
    confirmed: BOOKINGS.filter((b) => b.status === "confirmed").length,
    waitlist: BOOKINGS.filter((b) => b.status === "waitlist").length,
    cancelled: BOOKINGS.filter((b) => b.status === "cancelled").length,
  };

  return (
    <div className="p-4 sm:p-6 lg:p-10 space-y-6" data-testid="booking-management-page">
      <div className="flex flex-col sm:flex-row sm:items-end justify-between gap-4">
        <div>
          <p className="text-label mb-3">Bookings</p>
          <h1 className="font-display text-3xl sm:text-4xl font-semibold tracking-tighter">Manage bookings</h1>
          <p className="text-sm text-muted-foreground mt-2">{rows.length} of {BOOKINGS.length} bookings shown</p>
        </div>
        <div className="flex gap-2">
          <Button data-testid="bm-export" variant="outline" onClick={() => toast.success("Exported CSV")}><Download className="h-4 w-4" /> Export</Button>
          <Button data-testid="bm-email-all" onClick={() => toast.success("Email queued for all attendees")} className="bg-foreground text-background hover:bg-foreground/90"><Mail className="h-4 w-4" /> Email all</Button>
        </div>
      </div>

      <div className="flex flex-col sm:flex-row sm:items-center gap-3">
        <div className="flex flex-wrap gap-2">
          {FILTERS.map((f) => (
            <button
              key={f.id}
              data-testid={`bm-filter-${f.id}`}
              onClick={() => setFilter(f.id)}
              className={`rounded-full px-3 py-1.5 text-xs font-medium border transition-colors inline-flex items-center gap-1.5 ${
                filter === f.id ? "bg-foreground text-background border-foreground" : "bg-card border-border hover:bg-secondary"
              }`}
            >
              {f.label}
              <span className={`rounded-full text-[10px] px-1.5 py-0.5 font-mono ${filter === f.id ? "bg-background/20" : "bg-secondary"}`}>{counts[f.id]}</span>
            </button>
          ))}
        </div>
        <div className="relative flex-1 sm:max-w-xs sm:ml-auto">
          <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
          <Input data-testid="bm-search" placeholder="Search member or game..." className="pl-9 h-10" value={q} onChange={(e) => setQ(e.target.value)} />
        </div>
      </div>

      <div className="rounded-lg border border-border bg-card overflow-hidden">
        <div className="overflow-x-auto">
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Member</TableHead>
                <TableHead>Game</TableHead>
                <TableHead className="hidden md:table-cell">Date</TableHead>
                <TableHead>Status</TableHead>
                <TableHead className="text-right">Amount</TableHead>
                <TableHead className="w-12"></TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {rows.map((b) => {
                const g = findGame(b.gameId);
                const c = g ? findCommunity(g.communityId) : null;
                return (
                  <TableRow key={b.id} data-testid={`bm-row-${b.id}`}>
                    <TableCell>
                      <div className="flex items-center gap-3">
                        <Avatar className="h-8 w-8"><AvatarFallback className="text-xs">{b.member[0]}</AvatarFallback></Avatar>
                        <div>
                          <p className="font-medium text-sm">{b.member}</p>
                          <p className="text-xs text-muted-foreground font-mono">{b.phone}</p>
                        </div>
                      </div>
                    </TableCell>
                    <TableCell>
                      <p className="text-sm font-medium">{g?.title}</p>
                      <p className="text-xs text-muted-foreground">{c?.name}</p>
                    </TableCell>
                    <TableCell className="hidden md:table-cell text-sm text-muted-foreground">
                      {g ? new Date(g.date).toLocaleDateString() : "—"}
                    </TableCell>
                    <TableCell>
                      <Badge variant="outline" className={
                        b.status === "confirmed" ? "border-emerald-500/40 text-emerald-600 dark:text-emerald-400 bg-emerald-500/10"
                          : b.status === "waitlist" ? "border-amber-500/40 text-amber-600 dark:text-amber-400 bg-amber-500/10"
                          : "border-red-500/40 text-red-500 bg-red-500/10"
                      }>{b.status}</Badge>
                    </TableCell>
                    <TableCell className="text-right font-mono text-sm">
                      {b.paid === 0 ? <span className="text-muted-foreground">Free</span> : `₹${b.paid}`}
                    </TableCell>
                    <TableCell>
                      <DropdownMenu>
                        <DropdownMenuTrigger asChild>
                          <button data-testid={`bm-actions-${b.id}`} className="h-8 w-8 inline-flex items-center justify-center rounded-md hover:bg-secondary">
                            <MoreHorizontal className="h-4 w-4" />
                          </button>
                        </DropdownMenuTrigger>
                        <DropdownMenuContent align="end">
                          <DropdownMenuItem onClick={() => toast.success("Member notified")}>Send reminder</DropdownMenuItem>
                          <DropdownMenuItem onClick={() => toast.success("Marked attended")}>Mark attended</DropdownMenuItem>
                          <DropdownMenuSeparator />
                          <DropdownMenuItem className="text-red-500" onClick={() => toast.success("Booking cancelled & refunded")}>Cancel & refund</DropdownMenuItem>
                        </DropdownMenuContent>
                      </DropdownMenu>
                    </TableCell>
                  </TableRow>
                );
              })}
            </TableBody>
          </Table>
        </div>
        {rows.length === 0 && (
          <div className="p-12 text-center text-sm text-muted-foreground">No bookings match your filters.</div>
        )}
      </div>
    </div>
  );
}
