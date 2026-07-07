import { ClipboardCheck, Info } from "lucide-react";

export default function PlatformAttendance() {
  return (
    <div className="p-4 sm:p-6 lg:p-10 space-y-6" data-testid="platform-attendance">
      <div>
        <p className="text-label">Platform Master</p>
        <h1 className="font-display text-3xl font-semibold tracking-tighter">Attendance</h1>
        <p className="text-sm text-muted-foreground mt-2">Cross-community attendance, fill rates, and no-show tracking.</p>
      </div>
      <div className="rounded-lg border border-dashed border-border bg-card/40 p-12 text-center max-w-2xl">
        <ClipboardCheck className="h-10 w-10 mx-auto text-muted-foreground mb-4" />
        <p className="font-display text-xl font-semibold">Attendance reports</p>
        <p className="text-sm text-muted-foreground mt-2">
          View check-in rates per event batch and community. Community admins can see fill rates in Analytics; platform-wide rollups will appear here.
        </p>
        <p className="text-xs text-muted-foreground mt-4 inline-flex items-center gap-1.5">
          <Info className="h-3.5 w-3.5" /> Attendance module foundation is planned — batch bookings are tracked in the new event model.
        </p>
      </div>
    </div>
  );
}
