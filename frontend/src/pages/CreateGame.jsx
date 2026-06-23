import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { SPORTS } from "@/lib/mockData";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { Switch } from "@/components/ui/switch";
import { Calendar } from "@/components/ui/calendar";
import { Popover, PopoverTrigger, PopoverContent } from "@/components/ui/popover";
import { Select, SelectTrigger, SelectValue, SelectContent, SelectItem } from "@/components/ui/select";
import { CalendarIcon, ArrowLeft, Sparkles } from "lucide-react";
import { toast } from "sonner";
import { format } from "date-fns";

export default function CreateGame() {
  const navigate = useNavigate();
  const [title, setTitle] = useState("");
  const [sport, setSport] = useState("basketball");
  const [date, setDate] = useState();
  const [time, setTime] = useState("19:00");
  const [duration, setDuration] = useState("90");
  const [venue, setVenue] = useState("");
  const [price, setPrice] = useState("250");
  const [capacity, setCapacity] = useState("10");
  const [skill, setSkill] = useState("All levels");
  const [waitlistEnabled, setWaitlistEnabled] = useState(true);
  const [recurring, setRecurring] = useState(false);
  const [notes, setNotes] = useState("");
  const [saving, setSaving] = useState(false);

  const handleSubmit = (e) => {
    e.preventDefault();
    if (!title) return toast.error("Add a title");
    if (!date) return toast.error("Pick a date");
    if (!venue) return toast.error("Add a venue");
    setSaving(true);
    setTimeout(() => {
      setSaving(false);
      toast.success("Game published! (mock)");
      navigate("/admin");
    }, 800);
  };

  return (
    <div className="p-4 sm:p-6 lg:p-10 max-w-3xl" data-testid="create-game-page">
      <button onClick={() => navigate(-1)} data-testid="create-game-back" className="text-sm text-muted-foreground hover:text-foreground inline-flex items-center gap-1.5 mb-4">
        <ArrowLeft className="h-4 w-4" /> Back
      </button>
      <div className="space-y-1 mb-8">
        <p className="text-label">New game</p>
        <h1 className="font-display text-3xl sm:text-4xl font-semibold tracking-tighter">Schedule a game</h1>
        <p className="text-sm text-muted-foreground">Members will see this in the feed instantly.</p>
      </div>

      <form onSubmit={handleSubmit} className="space-y-6">
        <div className="rounded-lg border border-border bg-card p-6 space-y-5">
          <Field label="Game title" htmlFor="title">
            <Input id="title" data-testid="cg-title" value={title} onChange={(e) => setTitle(e.target.value)} placeholder="e.g. Tuesday Night Pickup" className="h-11" />
          </Field>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-5">
            <Field label="Sport">
              <Select value={sport} onValueChange={setSport}>
                <SelectTrigger data-testid="cg-sport" className="h-11"><SelectValue /></SelectTrigger>
                <SelectContent>
                  {SPORTS.map((s) => <SelectItem key={s.id} value={s.id}>{s.icon} {s.name}</SelectItem>)}
                </SelectContent>
              </Select>
            </Field>
            <Field label="Skill level">
              <Select value={skill} onValueChange={setSkill}>
                <SelectTrigger data-testid="cg-skill" className="h-11"><SelectValue /></SelectTrigger>
                <SelectContent>
                  <SelectItem value="All levels">All levels</SelectItem>
                  <SelectItem value="Beginner">Beginner</SelectItem>
                  <SelectItem value="Intermediate">Intermediate</SelectItem>
                  <SelectItem value="Advanced">Advanced</SelectItem>
                </SelectContent>
              </Select>
            </Field>
          </div>

          <div className="grid grid-cols-1 sm:grid-cols-3 gap-5">
            <Field label="Date">
              <Popover>
                <PopoverTrigger asChild>
                  <Button data-testid="cg-date-trigger" type="button" variant="outline" className="w-full justify-start font-normal h-11">
                    <CalendarIcon className="h-4 w-4 mr-2" />
                    {date ? format(date, "PPP") : <span className="text-muted-foreground">Pick a date</span>}
                  </Button>
                </PopoverTrigger>
                <PopoverContent className="w-auto p-0" align="start">
                  <Calendar mode="single" selected={date} onSelect={setDate} initialFocus />
                </PopoverContent>
              </Popover>
            </Field>
            <Field label="Start time">
              <Input data-testid="cg-time" type="time" value={time} onChange={(e) => setTime(e.target.value)} className="h-11" />
            </Field>
            <Field label="Duration (min)">
              <Input data-testid="cg-duration" type="number" value={duration} onChange={(e) => setDuration(e.target.value)} className="h-11" />
            </Field>
          </div>

          <Field label="Venue">
            <Input data-testid="cg-venue" value={venue} onChange={(e) => setVenue(e.target.value)} placeholder="Carter Road Court, Bandra" className="h-11" />
          </Field>

          <div className="grid grid-cols-1 sm:grid-cols-2 gap-5">
            <Field label="Price per slot (₹)">
              <Input data-testid="cg-price" type="number" value={price} onChange={(e) => setPrice(e.target.value)} className="h-11" />
            </Field>
            <Field label="Total slots">
              <Input data-testid="cg-capacity" type="number" value={capacity} onChange={(e) => setCapacity(e.target.value)} className="h-11" />
            </Field>
          </div>

          <Field label="Notes (optional)">
            <Textarea data-testid="cg-notes" value={notes} onChange={(e) => setNotes(e.target.value)} placeholder="Bring water, non-marking shoes mandatory..." rows={3} />
          </Field>
        </div>

        <div className="rounded-lg border border-border bg-card p-6 space-y-4">
          <h3 className="font-display font-semibold">Advanced</h3>
          <ToggleRow
            testid="cg-toggle-waitlist"
            label="Enable waitlist"
            desc="Let members queue up if the game fills up"
            checked={waitlistEnabled}
            onChange={setWaitlistEnabled}
          />
          <ToggleRow
            testid="cg-toggle-recurring"
            label="Make this a recurring game"
            desc="Repeats weekly until you stop it"
            checked={recurring}
            onChange={setRecurring}
          />
          {recurring && (
            <div className="rounded-md bg-teal-500/10 border border-teal-500/30 p-3 text-xs text-teal-600 dark:text-teal-400 inline-flex items-start gap-2">
              <Sparkles className="h-4 w-4 mt-0.5 shrink-0" />
              <span>This will automatically publish a new game every {time} on the same weekday for the next 8 weeks.</span>
            </div>
          )}
        </div>

        <div className="flex flex-wrap gap-3">
          <Button data-testid="cg-publish" type="submit" disabled={saving} size="lg" className="bg-foreground text-background hover:bg-foreground/90">
            {saving ? "Publishing..." : "Publish game"}
          </Button>
          <Button data-testid="cg-draft" type="button" variant="outline" size="lg" onClick={() => toast.success("Saved as draft")}>Save as draft</Button>
        </div>
      </form>
    </div>
  );
}

function Field({ label, htmlFor, children }) {
  return (
    <div className="space-y-2">
      <Label htmlFor={htmlFor} className="text-xs font-medium">{label}</Label>
      {children}
    </div>
  );
}

function ToggleRow({ label, desc, checked, onChange, testid }) {
  return (
    <div className="flex items-center justify-between gap-4">
      <div>
        <p className="text-sm font-medium">{label}</p>
        <p className="text-xs text-muted-foreground">{desc}</p>
      </div>
      <Switch data-testid={testid} checked={checked} onCheckedChange={onChange} />
    </div>
  );
}
