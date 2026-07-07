import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "@/context/AuthContext";
import { SPORTS } from "@/lib/constants/sports";
import { adminEventsApi, toDateOnly, toTimeOnly, extractEventId } from "@/lib/api/adminEvents";
import { communitiesApi } from "@/lib/api/communities";
import { adminCommunityApi } from "@/lib/api/adminCommunity";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { Switch } from "@/components/ui/switch";
import { Calendar } from "@/components/ui/calendar";
import { Popover, PopoverTrigger, PopoverContent } from "@/components/ui/popover";
import { Select, SelectTrigger, SelectValue, SelectContent, SelectItem } from "@/components/ui/select";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { CalendarIcon, ArrowLeft, Plus, Trash2, ChevronRight, ChevronLeft } from "lucide-react";
import { toast } from "sonner";
import { format } from "date-fns";

const SPORT_API_MAP = {
  badminton: "Badminton",
  cricket: "Cricket",
  football: "Football",
  basketball: "Basketball",
  tennis: "Tennis",
  volleyball: "Volleyball",
  padel: "Pickleball",
  running: "Other",
};

const emptyBatch = (order = 0) => ({
  batchName: "",
  skillLevel: "",
  maxSlots: 6,
  pricePerPlayer: 150,
  genderRestriction: "",
  ageMin: "",
  ageMax: "",
  waitlistEnabled: true,
  waitlistLimit: 10,
  notes: "",
  displayOrder: order,
});

const emptySlot = (order = 0) => ({
  startTime: "21:00",
  endTime: "22:00",
  courtName: "",
  notes: "",
  displayOrder: order,
  batches: [emptyBatch(0)],
});

export default function CreateGame() {
  const navigate = useNavigate();
  const { isCommunityAdmin, isSuperAdmin } = useAuth();
  const [step, setStep] = useState(1);
  const [saving, setSaving] = useState(false);
  const [communities, setCommunities] = useState([]);
  const [lockedCommunityName, setLockedCommunityName] = useState("");
  const [step1Errors, setStep1Errors] = useState({});
  const [step2Errors, setStep2Errors] = useState({});

  const [communityId, setCommunityId] = useState("");
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [sport, setSport] = useState("badminton");
  const [venueName, setVenueName] = useState("");
  const [venueAddress, setVenueAddress] = useState("");
  const [city, setCity] = useState("");
  const [latitude, setLatitude] = useState("");
  const [longitude, setLongitude] = useState("");
  const [date, setDate] = useState();
  const [visibility, setVisibility] = useState("Public");
  const [cancellationPolicy, setCancellationPolicy] = useState("");
  const [bannerImageUrl, setBannerImageUrl] = useState("");
  const [timeSlots, setTimeSlots] = useState([emptySlot(0)]);

  useEffect(() => {
    if (isCommunityAdmin && !isSuperAdmin) {
      adminCommunityApi.getMyCommunity().then((data) => {
        setCommunityId(data.communityId);
        setLockedCommunityName(data.communityName);
        setCity((c) => c || data.city);
      }).catch((e) => toast.error(e.message || "Could not load your community"));
    } else {
      communitiesApi.list({ pageSize: 100 }).then((data) => {
        const items = data.items || [];
        setCommunities(items);
        if (items[0]?.id) setCommunityId(items[0].id);
      }).catch(() => {});
    }
  }, [isCommunityAdmin, isSuperAdmin]);

  const updateSlot = (idx, patch) => {
    setTimeSlots((prev) => prev.map((s, i) => (i === idx ? { ...s, ...patch } : s)));
  };

  const updateBatch = (slotIdx, batchIdx, patch) => {
    setTimeSlots((prev) =>
      prev.map((s, i) =>
        i !== slotIdx
          ? s
          : {
              ...s,
              batches: s.batches.map((b, j) => (j === batchIdx ? { ...b, ...patch } : b)),
            }
      )
    );
  };

  const addTimeSlot = () => {
    setTimeSlots((prev) => [...prev, emptySlot(prev.length)]);
  };

  const removeTimeSlot = (idx) => {
    if (timeSlots.length === 1) return toast.error("At least one time slot is required");
    setTimeSlots((prev) => prev.filter((_, i) => i !== idx).map((s, i) => ({ ...s, displayOrder: i })));
  };

  const addBatch = (slotIdx) => {
    setTimeSlots((prev) =>
      prev.map((s, i) =>
        i !== slotIdx ? s : { ...s, batches: [...s.batches, emptyBatch(s.batches.length)] }
      )
    );
  };

  const removeBatch = (slotIdx, batchIdx) => {
    setTimeSlots((prev) =>
      prev.map((s, i) => {
        if (i !== slotIdx) return s;
        if (s.batches.length === 1) return s;
        return {
          ...s,
          batches: s.batches.filter((_, j) => j !== batchIdx).map((b, j) => ({ ...b, displayOrder: j })),
        };
      })
    );
  };

  const validateStep1 = () => {
    const errs = {};
    if (!communityId) errs.communityId = "Community is required";
    if (!title.trim()) errs.title = "Event title is required";
    if (!venueName.trim()) errs.venueName = "Venue name is required";
    if (!city.trim()) errs.city = "City is required";
    if (!date) errs.date = "Event date is required";
    setStep1Errors(errs);
    if (Object.keys(errs).length) {
      toast.error("Please fill all required fields");
      return false;
    }
    return true;
  };

  const validateStep2 = () => {
    const errs = {};
    timeSlots.forEach((slot, si) => {
      if (slot.startTime >= slot.endTime) {
        errs[`slot_${si}_time`] = "Start time must be before end time";
      }
      slot.batches.forEach((batch, bi) => {
        if (!batch.batchName.trim()) errs[`batch_${si}_${bi}_name`] = "Batch name required";
        if (!batch.skillLevel.trim()) errs[`batch_${si}_${bi}_skill`] = "Skill level required";
        if (Number(batch.maxSlots) <= 0) errs[`batch_${si}_${bi}_slots`] = "Max slots must be > 0";
        if (Number(batch.pricePerPlayer) < 0) errs[`batch_${si}_${bi}_price`] = "Price cannot be negative";
      });
    });
    setStep2Errors(errs);
    if (Object.keys(errs).length) {
      toast.error("Please fix batch and time slot errors");
      return false;
    }
    return true;
  };

  const buildPayload = (publish = false) => ({
    communityId,
    title,
    description,
    sportType: SPORT_API_MAP[sport] || "Badminton",
    venueName,
    venueAddress,
    city,
    latitude: latitude ? parseFloat(latitude) : null,
    longitude: longitude ? parseFloat(longitude) : null,
    eventDate: toDateOnly(date),
    visibility,
    cancellationPolicy: cancellationPolicy || null,
    bannerImageUrl: bannerImageUrl || null,
    timeSlots: timeSlots.map((slot, si) => ({
      startTime: toTimeOnly(slot.startTime),
      endTime: toTimeOnly(slot.endTime),
      courtName: slot.courtName || null,
      notes: slot.notes || null,
      displayOrder: si,
      batches: slot.batches.map((b, bi) => ({
        batchName: b.batchName,
        skillLevel: b.skillLevel,
        maxSlots: Number(b.maxSlots),
        pricePerPlayer: Number(b.pricePerPlayer),
        genderRestriction: b.genderRestriction || null,
        ageMin: b.ageMin ? Number(b.ageMin) : null,
        ageMax: b.ageMax ? Number(b.ageMax) : null,
        waitlistEnabled: b.waitlistEnabled,
        waitlistLimit: Number(b.waitlistLimit) || 0,
        bookingOpenAt: null,
        bookingCloseAt: null,
        notes: b.notes || null,
        displayOrder: bi,
      })),
    })),
    _publish: publish,
  });

  const handleSave = async (publish = false) => {
    if (!validateStep1() || !validateStep2()) return;
    setSaving(true);
    try {
      const payload = buildPayload(publish);
      delete payload._publish;
      const result = await adminEventsApi.create(payload);
      const eventId = extractEventId(result);
      if (publish && eventId) {
        await adminEventsApi.publish(eventId);
      } else if (publish && !eventId) {
        throw new Error("Event created but could not publish — missing event ID");
      }
      toast.success(publish ? "Event published!" : "Event saved as draft");
      navigate(eventId ? `/admin/games/${eventId}/manage` : "/admin");
    } catch (e) {
      toast.error(e.message || "Failed to create event");
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="p-4 sm:p-6 lg:p-10 max-w-4xl" data-testid="create-game-page">
      <button onClick={() => navigate(-1)} data-testid="create-game-back" className="text-sm text-muted-foreground hover:text-foreground inline-flex items-center gap-1.5 mb-4">
        <ArrowLeft className="h-4 w-4" /> Back
      </button>

      <div className="space-y-1 mb-6">
        <p className="text-label">New event · Step {step} of 3</p>
        <h1 className="font-display text-3xl sm:text-4xl font-semibold tracking-tighter">
          {step === 1 ? "Event details" : step === 2 ? "Time slots" : "Review & publish"}
        </h1>
      </div>

      <div className="flex gap-2 mb-8">
        {[1, 2, 3].map((n) => (
          <div key={n} className={`h-1 flex-1 rounded-full ${step >= n ? "bg-teal-500" : "bg-border"}`} />
        ))}
      </div>

      {step === 1 && (
        <div className="space-y-5 rounded-lg border border-border bg-card p-6">
          <Field label="Community" required error={step1Errors.communityId}>
            {isCommunityAdmin && !isSuperAdmin ? (
              <div className="h-11 flex items-center px-3 rounded-md border border-border bg-secondary/40 text-sm font-medium">
                {lockedCommunityName || "Loading your community..."}
              </div>
            ) : (
              <Select value={communityId} onValueChange={setCommunityId}>
                <SelectTrigger data-testid="cg-community" className={`h-11 ${step1Errors.communityId ? "border-red-500" : ""}`}>
                  <SelectValue placeholder="Select community" />
                </SelectTrigger>
                <SelectContent>
                  {communities.map((c) => (
                    <SelectItem key={c.id} value={c.id}>{c.name}</SelectItem>
                  ))}
                </SelectContent>
              </Select>
            )}
          </Field>
          <Field label="Event title" required error={step1Errors.title}>
            <Input data-testid="cg-title" value={title} onChange={(e) => setTitle(e.target.value)} className={`h-11 ${step1Errors.title ? "border-red-500" : ""}`} placeholder="LPS PD VIHAR Evening Session" />
          </Field>
          <Field label="Description">
            <Textarea data-testid="cg-description" value={description} onChange={(e) => setDescription(e.target.value)} rows={3} />
          </Field>
          <div className="grid grid-cols-1 sm:grid-cols-2 gap-5">
            <Field label="Sport type">
              <Select value={sport} onValueChange={setSport}>
                <SelectTrigger data-testid="cg-sport" className="h-11"><SelectValue /></SelectTrigger>
                <SelectContent>
                  {SPORTS.map((s) => <SelectItem key={s.id} value={s.id}>{s.icon} {s.name}</SelectItem>)}
                </SelectContent>
              </Select>
            </Field>
            <Field label="Visibility">
              <Select value={visibility} onValueChange={setVisibility}>
                <SelectTrigger className="h-11"><SelectValue /></SelectTrigger>
                <SelectContent>
                  <SelectItem value="Public">Public</SelectItem>
                  <SelectItem value="Private">Private</SelectItem>
                </SelectContent>
              </Select>
            </Field>
          </div>
          <Field label="Venue name" required error={step1Errors.venueName}>
            <Input data-testid="cg-venue" value={venueName} onChange={(e) => setVenueName(e.target.value)} className={`h-11 ${step1Errors.venueName ? "border-red-500" : ""}`} placeholder="LPS PD VIHAR" />
          </Field>
          <Field label="Venue address">
            <Input value={venueAddress} onChange={(e) => setVenueAddress(e.target.value)} className="h-11" />
          </Field>
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-5">
            <Field label="City" required error={step1Errors.city}>
              <Input value={city} onChange={(e) => setCity(e.target.value)} className={`h-11 ${step1Errors.city ? "border-red-500" : ""}`} />
            </Field>
            <Field label="Latitude (optional)">
              <Input value={latitude} onChange={(e) => setLatitude(e.target.value)} className="h-11" type="number" step="any" />
            </Field>
            <Field label="Longitude (optional)">
              <Input value={longitude} onChange={(e) => setLongitude(e.target.value)} className="h-11" type="number" step="any" />
            </Field>
          </div>
          <Field label="Event date" required error={step1Errors.date}>
            <Popover>
              <PopoverTrigger asChild>
                <Button data-testid="cg-date-trigger" type="button" variant="outline" className={`w-full justify-start font-normal h-11 ${step1Errors.date ? "border-red-500" : ""}`}>
                  <CalendarIcon className="h-4 w-4 mr-2" />
                  {date ? format(date, "PPP") : <span className="text-muted-foreground">Pick a date</span>}
                </Button>
              </PopoverTrigger>
              <PopoverContent className="w-auto p-0" align="start">
                <Calendar mode="single" selected={date} onSelect={setDate} initialFocus />
              </PopoverContent>
            </Popover>
          </Field>
          <Field label="Cancellation policy">
            <Textarea value={cancellationPolicy} onChange={(e) => setCancellationPolicy(e.target.value)} rows={2} />
          </Field>
          <Field label="Banner image URL (optional)">
            <Input value={bannerImageUrl} onChange={(e) => setBannerImageUrl(e.target.value)} className="h-11" />
          </Field>
        </div>
      )}

      {step === 2 && (
        <div className="space-y-4">
          {timeSlots.map((slot, si) => (
            <Card key={si}>
              <CardHeader className="flex flex-row items-center justify-between pb-2">
                <CardTitle className="text-base font-medium">
                  Time slot {si + 1}
                  {step2Errors[`slot_${si}_time`] && (
                    <span className="block text-xs text-red-500 font-normal mt-1">{step2Errors[`slot_${si}_time`]}</span>
                  )}
                </CardTitle>
                <Button type="button" variant="ghost" size="sm" onClick={() => removeTimeSlot(si)}>
                  <Trash2 className="h-4 w-4" />
                </Button>
              </CardHeader>
              <CardContent className="space-y-4">
                <div className="grid grid-cols-2 sm:grid-cols-4 gap-4">
                  <Field label="Start">
                    <Input type="time" value={slot.startTime} onChange={(e) => updateSlot(si, { startTime: e.target.value })} className="h-10" />
                  </Field>
                  <Field label="End">
                    <Input type="time" value={slot.endTime} onChange={(e) => updateSlot(si, { endTime: e.target.value })} className="h-10" />
                  </Field>
                  <Field label="Court (optional)">
                    <Input value={slot.courtName} onChange={(e) => updateSlot(si, { courtName: e.target.value })} className="h-10" />
                  </Field>
                  <Field label="Notes">
                    <Input value={slot.notes} onChange={(e) => updateSlot(si, { notes: e.target.value })} className="h-10" />
                  </Field>
                </div>

                <div className="space-y-3 border-t border-border pt-4">
                  <p className="text-xs font-medium text-muted-foreground uppercase tracking-wide">Batches / skill groups</p>
                  {slot.batches.map((batch, bi) => (
                    <div key={bi} className="rounded-md border border-border p-4 space-y-3 bg-secondary/20">
                      <div className="flex justify-between items-center">
                        <span className="text-sm font-medium">Batch {bi + 1}</span>
                        <Button type="button" variant="ghost" size="sm" onClick={() => removeBatch(si, bi)}>
                          <Trash2 className="h-3.5 w-3.5" />
                        </Button>
                      </div>
                      <div className="grid grid-cols-1 sm:grid-cols-2 gap-3">
                        <Field label="Batch name" required error={step2Errors[`batch_${si}_${bi}_name`]}>
                          <Input value={batch.batchName} onChange={(e) => updateBatch(si, bi, { batchName: e.target.value })} placeholder="Beginner" className={`h-10 ${step2Errors[`batch_${si}_${bi}_name`] ? "border-red-500" : ""}`} />
                        </Field>
                        <Field label="Skill level tag" required error={step2Errors[`batch_${si}_${bi}_skill`]}>
                          <Input value={batch.skillLevel} onChange={(e) => updateBatch(si, bi, { skillLevel: e.target.value })} placeholder="Beginner" className={`h-10 ${step2Errors[`batch_${si}_${bi}_skill`] ? "border-red-500" : ""}`} />
                        </Field>
                        <Field label="Max slots" required error={step2Errors[`batch_${si}_${bi}_slots`]}>
                          <Input type="number" value={batch.maxSlots} onChange={(e) => updateBatch(si, bi, { maxSlots: e.target.value })} className={`h-10 ${step2Errors[`batch_${si}_${bi}_slots`] ? "border-red-500" : ""}`} />
                        </Field>
                        <Field label="Price per player (₹)" required error={step2Errors[`batch_${si}_${bi}_price`]}>
                          <Input type="number" value={batch.pricePerPlayer} onChange={(e) => updateBatch(si, bi, { pricePerPlayer: e.target.value })} className={`h-10 ${step2Errors[`batch_${si}_${bi}_price`] ? "border-red-500" : ""}`} />
                        </Field>
                        <Field label="Gender restriction">
                          <Input value={batch.genderRestriction} onChange={(e) => updateBatch(si, bi, { genderRestriction: e.target.value })} placeholder="Optional" className="h-10" />
                        </Field>
                        <Field label="Waitlist limit">
                          <Input type="number" value={batch.waitlistLimit} onChange={(e) => updateBatch(si, bi, { waitlistLimit: e.target.value })} className="h-10" />
                        </Field>
                      </div>
                      <div className="flex items-center justify-between">
                        <span className="text-sm">Waitlist enabled</span>
                        <Switch checked={batch.waitlistEnabled} onCheckedChange={(v) => updateBatch(si, bi, { waitlistEnabled: v })} />
                      </div>
                    </div>
                  ))}
                  <Button type="button" variant="outline" size="sm" onClick={() => addBatch(si)}>
                    <Plus className="h-4 w-4 mr-1" /> Add batch
                  </Button>
                </div>
              </CardContent>
            </Card>
          ))}
          <Button type="button" variant="outline" onClick={addTimeSlot} data-testid="cg-add-timeslot">
            <Plus className="h-4 w-4 mr-1" /> Add time slot
          </Button>
        </div>
      )}

      {step === 3 && (
        <div className="rounded-lg border border-border bg-card p-6 space-y-4 text-sm">
          <p><strong>{title}</strong> · {venueName} · {date ? format(date, "d MMMM") : ""}</p>
          {timeSlots.map((slot, si) => (
            <div key={si} className="border-t border-border pt-3">
              <p className="font-medium">{slot.startTime} – {slot.endTime}</p>
              <ul className="mt-2 space-y-1 text-muted-foreground">
                {slot.batches.map((b, bi) => (
                  <li key={bi}>• {b.batchName || "Unnamed"} — {b.maxSlots} slots — ₹{b.pricePerPlayer}</li>
                ))}
              </ul>
            </div>
          ))}
        </div>
      )}

      <div className="flex flex-wrap gap-3 mt-8">
        {step > 1 && (
          <Button type="button" variant="outline" onClick={() => setStep((s) => s - 1)}>
            <ChevronLeft className="h-4 w-4" /> Back
          </Button>
        )}
        {step < 3 && (
          <Button
            type="button"
            onClick={() => {
              if (step === 1 && !validateStep1()) return;
              if (step === 2 && !validateStep2()) return;
              setStep((s) => s + 1);
            }}
          >
            Next <ChevronRight className="h-4 w-4" />
          </Button>
        )}
        {step === 3 && (
          <>
            <Button data-testid="cg-draft" type="button" variant="outline" disabled={saving} onClick={() => handleSave(false)}>
              Save as draft
            </Button>
            <Button data-testid="cg-publish" type="button" disabled={saving} className="bg-foreground text-background" onClick={() => handleSave(true)}>
              {saving ? "Publishing..." : "Publish event"}
            </Button>
          </>
        )}
      </div>
    </div>
  );
}

function Field({ label, required, error, children }) {
  return (
    <div className="space-y-2">
      <Label className="text-xs font-medium">
        {label}
        {required && <span className="text-red-500 ml-0.5">*</span>}
      </Label>
      {children}
      {error && <p className="text-xs text-red-500">{error}</p>}
    </div>
  );
}
