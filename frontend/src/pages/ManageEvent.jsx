import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import { adminEventsApi, formatTime12 } from "@/lib/api/adminEvents";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import {
  ArrowLeft,
  Plus,
  Trash2,
  Send,
  Ban,
  Copy,
  Pencil,
  Users,
  Clock,
} from "lucide-react";
import { toast } from "sonner";
import { format, parseISO } from "date-fns";

export default function ManageEvent() {
  const { id } = useParams();
  const navigate = useNavigate();
  const [event, setEvent] = useState(null);
  const [loading, setLoading] = useState(true);
  const [editing, setEditing] = useState(false);
  const [form, setForm] = useState({});

  const load = async () => {
    try {
      const data = await adminEventsApi.getFullDetails(id);
      const session = data.session || data.Session;
      const slots = data.timeSlots || data.TimeSlots || [];
      setEvent({ session, timeSlots: slots });
      setForm({
        title: session.title,
        description: session.description || "",
        venueName: session.venueName,
        venueAddress: session.venueAddress || "",
        city: session.city,
        cancellationPolicy: session.cancellationPolicy || "",
      });
    } catch (e) {
      toast.error(e.message || "Failed to load event");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    load();
  }, [id]);

  const session = event?.session;
  const timeSlots = event?.timeSlots || [];

  const handlePublish = async () => {
    try {
      await adminEventsApi.publish(id);
      toast.success("Event published");
      load();
    } catch (e) {
      toast.error(e.message);
    }
  };

  const handleCancel = async () => {
    if (!window.confirm("Cancel this entire event?")) return;
    try {
      await adminEventsApi.cancel(id);
      toast.success("Event cancelled");
      load();
    } catch (e) {
      toast.error(e.message);
    }
  };

  const handleDuplicate = async () => {
    try {
      const copy = await adminEventsApi.duplicate(id);
      const newId = copy.session?.id || copy.Session?.id;
      toast.success("Event duplicated as draft");
      if (newId) navigate(`/admin/games/${newId}/manage`);
    } catch (e) {
      toast.error(e.message);
    }
  };

  const handleSaveDetails = async () => {
    try {
      await adminEventsApi.update(id, {
        title: form.title,
        description: form.description,
        sportType: session.sportType,
        venueName: form.venueName,
        venueAddress: form.venueAddress,
        city: form.city,
        latitude: session.latitude,
        longitude: session.longitude,
        eventDate: session.eventDate,
        visibility: session.visibility,
        cancellationPolicy: form.cancellationPolicy,
        bannerImageUrl: session.bannerImageUrl,
      });
      toast.success("Event details updated");
      setEditing(false);
      load();
    } catch (e) {
      toast.error(e.message);
    }
  };

  const handleDeleteBatch = async (batchId) => {
    if (!window.confirm("Delete this batch?")) return;
    try {
      await adminEventsApi.deleteBatch(batchId);
      toast.success("Batch deleted");
      load();
    } catch (e) {
      toast.error(e.message);
    }
  };

  const handleDeleteSlot = async (slotId) => {
    if (!window.confirm("Delete this time slot and all its batches?")) return;
    try {
      await adminEventsApi.deleteTimeSlot(slotId);
      toast.success("Time slot deleted");
      load();
    } catch (e) {
      toast.error(e.message);
    }
  };

  const formatSlotTime = (t) => {
    if (!t) return "";
    const s = typeof t === "string" ? t.slice(0, 5) : t;
    return formatTime12(s);
  };

  if (loading) {
    return <div className="p-10 text-muted-foreground">Loading event...</div>;
  }

  if (!session) {
    return <div className="p-10">Event not found</div>;
  }

  const eventDateLabel = session.eventDate
    ? format(typeof session.eventDate === "string" ? parseISO(session.eventDate) : new Date(session.eventDate), "d MMMM")
    : "";

  return (
    <div className="p-4 sm:p-6 lg:p-10 max-w-4xl space-y-8" data-testid="manage-event-page">
      <button onClick={() => navigate("/admin")} className="text-sm text-muted-foreground hover:text-foreground inline-flex items-center gap-1.5">
        <ArrowLeft className="h-4 w-4" /> Back to dashboard
      </button>

      <div className="flex flex-col sm:flex-row sm:items-start justify-between gap-4">
        <div>
          <p className="text-label mb-1">Manage event</p>
          <h1 className="font-display text-3xl font-semibold tracking-tighter">
            {eventDateLabel} – {session.venueName}
          </h1>
          <p className="text-sm text-muted-foreground mt-1">{session.title}</p>
          <Badge className="mt-2" variant={session.status === "Published" ? "default" : "outline"}>
            {session.status}
          </Badge>
        </div>
        <div className="flex flex-wrap gap-2">
          {session.status === "Draft" && (
            <Button onClick={handlePublish} data-testid="manage-publish">
              <Send className="h-4 w-4" /> Publish
            </Button>
          )}
          {session.status !== "Cancelled" && (
            <Button variant="outline" onClick={handleCancel}>
              <Ban className="h-4 w-4" /> Cancel event
            </Button>
          )}
          <Button variant="outline" onClick={handleDuplicate}>
            <Copy className="h-4 w-4" /> Duplicate
          </Button>
          <Button variant="ghost" onClick={() => setEditing((e) => !e)}>
            <Pencil className="h-4 w-4" /> Edit details
          </Button>
        </div>
      </div>

      {editing && (
        <Card>
          <CardHeader><CardTitle className="text-base">Edit event details</CardTitle></CardHeader>
          <CardContent className="space-y-4">
            <div className="grid gap-4 sm:grid-cols-2">
              <div className="space-y-2">
                <Label>Title</Label>
                <Input value={form.title} onChange={(e) => setForm({ ...form, title: e.target.value })} />
              </div>
              <div className="space-y-2">
                <Label>Venue</Label>
                <Input value={form.venueName} onChange={(e) => setForm({ ...form, venueName: e.target.value })} />
              </div>
            </div>
            <div className="space-y-2">
              <Label>Description</Label>
              <Input value={form.description} onChange={(e) => setForm({ ...form, description: e.target.value })} />
            </div>
            <Button onClick={handleSaveDetails}>Save changes</Button>
          </CardContent>
        </Card>
      )}

      <section className="space-y-4">
        {timeSlots.map((slot) => (
          <Card key={slot.id}>
            <CardHeader className="flex flex-row items-center justify-between pb-2">
              <CardTitle className="text-base font-medium inline-flex items-center gap-2">
                <Clock className="h-4 w-4 text-muted-foreground" />
                {formatSlotTime(slot.startTime)} – {formatSlotTime(slot.endTime)}
                {slot.courtName && <span className="text-muted-foreground font-normal">· {slot.courtName}</span>}
              </CardTitle>
              <Button variant="ghost" size="sm" onClick={() => handleDeleteSlot(slot.id)}>
                <Trash2 className="h-4 w-4" />
              </Button>
            </CardHeader>
            <CardContent className="divide-y divide-border">
              {(slot.batches || []).map((batch) => {
                const fill = batch.maxSlots > 0 ? Math.round((batch.bookedCount / batch.maxSlots) * 100) : 0;
                const soldOut = batch.bookedCount >= batch.maxSlots;
                return (
                  <div key={batch.id} className="py-3 flex items-center justify-between gap-4">
                    <div className="min-w-0">
                      <p className="font-medium truncate">{batch.batchName}</p>
                      <p className="text-xs text-muted-foreground">{batch.skillLevel} · ₹{batch.pricePerPlayer}</p>
                    </div>
                    <div className="flex items-center gap-3 shrink-0">
                      <span className="font-display font-semibold tabular-nums">
                        {batch.bookedCount}/{batch.maxSlots}
                      </span>
                      {batch.waitlistCount > 0 && (
                        <span className="text-xs text-muted-foreground inline-flex items-center gap-1">
                          <Users className="h-3 w-3" /> WL {batch.waitlistCount}
                        </span>
                      )}
                      <Badge variant={soldOut ? "default" : "outline"}>{soldOut ? "Full" : batch.status}</Badge>
                      <Button variant="ghost" size="sm" onClick={() => handleDeleteBatch(batch.id)}>
                        <Trash2 className="h-3.5 w-3.5" />
                      </Button>
                    </div>
                  </div>
                );
              })}
            </CardContent>
          </Card>
        ))}
      </section>
    </div>
  );
}
