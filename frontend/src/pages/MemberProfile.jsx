import { useEffect, useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { memberProfileApi } from "@/lib/api/memberProfile";
import { SPORTS } from "@/lib/constants/sports";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { ArrowLeft, User } from "lucide-react";
import { toast } from "sonner";

const PLAY_LEVELS = ["Beginner", "Intermediate", "Advanced"];
const GENDERS = ["Male", "Female", "Other"];

export default function MemberProfile() {
  const navigate = useNavigate();
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [phoneNumber, setPhoneNumber] = useState("");
  const [form, setForm] = useState({
    displayName: "",
    dateOfBirth: "",
    addressLine: "",
    state: "",
    country: "India",
    pincode: "",
    favoriteSports: [],
    playLevel: "",
    gender: "",
    email: "",
  });

  const load = () => {
    setLoading(true);
    memberProfileApi
      .getMyProfile()
      .then((p) => {
        setPhoneNumber(p.phoneNumber || "");
        setForm({
          displayName: p.displayName || "",
          dateOfBirth: p.dateOfBirth || "",
          addressLine: p.addressLine || "",
          state: p.state || "",
          country: p.country || "India",
          pincode: p.pincode || "",
          favoriteSports: p.favoriteSports || [],
          playLevel: p.playLevel || "",
          gender: p.gender || "",
          email: p.email || "",
        });
      })
      .catch((e) => toast.error(e.message))
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    load();
  }, []);

  const toggleSport = (sportId) => {
    setForm((f) => ({
      ...f,
      favoriteSports: f.favoriteSports.includes(sportId)
        ? f.favoriteSports.filter((s) => s !== sportId)
        : [...f.favoriteSports, sportId],
    }));
  };

  const handleSave = async (e) => {
    e.preventDefault();
    if (!form.displayName.trim()) return toast.error("Name is required");
    if (!form.dateOfBirth) return toast.error("Date of birth is required");
    if (!form.email.trim()) return toast.error("Email is required");
    if (!form.addressLine.trim()) return toast.error("Address is required");
    if (!form.state.trim()) return toast.error("State is required");
    if (!form.country.trim()) return toast.error("Country is required");
    if (!form.pincode.trim()) return toast.error("Pincode is required");
    if (form.favoriteSports.length === 0) return toast.error("Select at least one favourite sport");
    if (!form.playLevel) return toast.error("Select your play level");
    if (!form.gender) return toast.error("Select gender");

    setSaving(true);
    try {
      await memberProfileApi.updateProfile({
        displayName: form.displayName.trim(),
        dateOfBirth: form.dateOfBirth,
        addressLine: form.addressLine.trim(),
        state: form.state.trim(),
        country: form.country.trim(),
        pincode: form.pincode.trim(),
        favoriteSports: form.favoriteSports,
        playLevel: form.playLevel,
        gender: form.gender,
        email: form.email.trim(),
      });
      toast.success("Profile saved");
      navigate("/dashboard");
    } catch (err) {
      toast.error(err.message || "Failed to save profile");
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return <div className="max-w-3xl mx-auto px-4 py-16 text-muted-foreground">Loading profile...</div>;
  }

  return (
    <div className="max-w-3xl space-y-8" data-testid="member-profile-page">
      <button
        onClick={() => navigate(-1)}
        className="text-sm text-muted-foreground hover:text-foreground inline-flex items-center gap-1.5"
      >
        <ArrowLeft className="h-4 w-4" /> Back
      </button>

      <div>
        <p className="text-label inline-flex items-center gap-1.5">
          <User className="h-3.5 w-3.5" /> Player profile
        </p>
        <h1 className="font-display text-3xl font-semibold tracking-tighter">My Profile</h1>
        <p className="text-sm text-muted-foreground mt-2">Complete your profile to get the best game recommendations.</p>
      </div>

      <form onSubmit={handleSave} className="rounded-lg border border-border bg-card p-6 space-y-6">
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <Field label="Name *" className="sm:col-span-2">
            <Input
              data-testid="member-profile-name"
              value={form.displayName}
              onChange={(e) => setForm({ ...form, displayName: e.target.value })}
              placeholder="Your full name"
            />
          </Field>

          <Field label="Phone (login)">
            <Input value={phoneNumber ? `+91 ${phoneNumber}` : ""} disabled className="bg-muted" />
          </Field>

          <Field label="Email *">
            <Input
              data-testid="member-profile-email"
              type="email"
              value={form.email}
              onChange={(e) => setForm({ ...form, email: e.target.value })}
              placeholder="you@example.com"
            />
          </Field>

          <Field label="Date of birth *">
            <Input
              data-testid="member-profile-dob"
              type="date"
              value={form.dateOfBirth}
              onChange={(e) => setForm({ ...form, dateOfBirth: e.target.value })}
            />
          </Field>

          <Field label="Gender *">
            <select
              data-testid="member-profile-gender"
              value={form.gender}
              onChange={(e) => setForm({ ...form, gender: e.target.value })}
              className="flex h-10 w-full rounded-md border border-input bg-background px-3 py-2 text-sm"
            >
              <option value="">Select gender</option>
              {GENDERS.map((g) => (
                <option key={g} value={g}>{g}</option>
              ))}
            </select>
          </Field>

          <Field label="Play level *" className="sm:col-span-2">
            <div className="flex flex-wrap gap-2">
              {PLAY_LEVELS.map((level) => (
                <button
                  key={level}
                  type="button"
                  data-testid={`member-profile-level-${level.toLowerCase()}`}
                  onClick={() => setForm({ ...form, playLevel: level })}
                  className={`rounded-full px-4 py-1.5 text-xs font-medium border transition-colors ${
                    form.playLevel === level
                      ? "bg-foreground text-background border-foreground"
                      : "border-border hover:bg-secondary"
                  }`}
                >
                  {level}
                </button>
              ))}
            </div>
          </Field>
        </div>

        <div className="space-y-4 border-t border-border pt-6">
          <p className="text-sm font-medium">Address</p>
          <Field label="Street / locality *">
            <Input
              data-testid="member-profile-address"
              value={form.addressLine}
              onChange={(e) => setForm({ ...form, addressLine: e.target.value })}
              placeholder="Flat, street, area"
            />
          </Field>
          <div className="grid grid-cols-1 sm:grid-cols-3 gap-4">
            <Field label="State *">
              <Input value={form.state} onChange={(e) => setForm({ ...form, state: e.target.value })} />
            </Field>
            <Field label="Country *">
              <Input value={form.country} onChange={(e) => setForm({ ...form, country: e.target.value })} />
            </Field>
            <Field label="Pincode *">
              <Input
                data-testid="member-profile-pincode"
                value={form.pincode}
                onChange={(e) => setForm({ ...form, pincode: e.target.value.replace(/\D/g, "").slice(0, 6) })}
                placeholder="400001"
              />
            </Field>
          </div>
        </div>

        <div className="space-y-3 border-t border-border pt-6">
          <Label>Favourite sports *</Label>
          <div className="flex flex-wrap gap-2">
            {SPORTS.map((s) => (
              <button
                key={s.id}
                type="button"
                data-testid={`member-profile-sport-${s.id}`}
                onClick={() => toggleSport(s.id)}
                className={`rounded-full px-3 py-1.5 text-xs font-medium border transition-colors inline-flex items-center gap-1.5 ${
                  form.favoriteSports.includes(s.id)
                    ? "bg-teal-500/15 border-teal-500/50 text-teal-700 dark:text-teal-300"
                    : "border-border hover:bg-secondary"
                }`}
              >
                <span>{s.icon}</span> {s.name}
              </button>
            ))}
          </div>
        </div>

        <div className="flex gap-2 pt-2">
          <Button type="submit" disabled={saving} data-testid="member-profile-save">
            {saving ? "Saving..." : "Save profile"}
          </Button>
          <Link to="/dashboard">
            <Button type="button" variant="outline">Cancel</Button>
          </Link>
        </div>
      </form>
    </div>
  );
}

function Field({ label, children, className = "" }) {
  return (
    <div className={`space-y-2 ${className}`}>
      <Label className="text-xs text-muted-foreground">{label}</Label>
      {children}
    </div>
  );
}
