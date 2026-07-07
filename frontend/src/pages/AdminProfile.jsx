import { useEffect, useState } from "react";
import { adminCommunityApi, kycImageUrl } from "@/lib/api/adminCommunity";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Badge } from "@/components/ui/badge";
import { Users, Upload, Image as ImageIcon } from "lucide-react";
import { toast } from "sonner";

export default function AdminProfile() {
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [uploading, setUploading] = useState(null);
  const [form, setForm] = useState({
    displayName: "",
    address: "",
    instagramUrl: "",
    facebookUrl: "",
    phoneNumber: "",
    contactEmail: "",
  });

  const load = () => {
    setLoading(true);
    adminCommunityApi
      .getMyCommunity()
      .then((res) => {
        setData(res);
        const p = res.profile;
        setForm({
          displayName: p.displayName || "",
          address: p.address || "",
          instagramUrl: p.instagramUrl || "",
          facebookUrl: p.facebookUrl || "",
          phoneNumber: p.phoneNumber || "",
          contactEmail: p.contactEmail || "",
        });
      })
      .catch((e) => toast.error(e.message))
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    load();
  }, []);

  const handleSave = async (e) => {
    e.preventDefault();
    if (!form.displayName.trim()) return toast.error("Name is required");
    if (!form.phoneNumber.trim()) return toast.error("Phone number is required");
    if (!form.contactEmail.trim()) return toast.error("Email is required");
    setSaving(true);
    try {
      await adminCommunityApi.updateProfile(form);
      toast.success("Profile updated");
      load();
    } catch (err) {
      toast.error(err.message);
    } finally {
      setSaving(false);
    }
  };

  const handleUpload = async (documentType, file) => {
    if (!file) return;
    setUploading(documentType);
    try {
      await adminCommunityApi.uploadKyc(documentType, file);
      toast.success(`${documentType === "aadhaar" ? "Aadhaar" : "PAN"} uploaded`);
      load();
    } catch (err) {
      toast.error(err.message);
    } finally {
      setUploading(null);
    }
  };

  if (loading) return <div className="p-10 text-muted-foreground">Loading profile...</div>;
  if (!data) return <div className="p-10">No community assigned. Contact platform admin.</div>;

  const profile = data.profile;

  return (
    <div className="p-4 sm:p-6 lg:p-10 max-w-3xl space-y-8" data-testid="admin-profile-page">
      <div>
        <p className="text-label">Community Admin</p>
        <h1 className="font-display text-3xl font-semibold tracking-tighter">My Profile</h1>
        <p className="text-sm text-muted-foreground mt-2">Manage your community contact details and verification documents.</p>
      </div>

      <div className="rounded-lg border border-border bg-card p-6 space-y-4">
        <div className="flex items-center justify-between gap-4">
          <div>
            <Label className="text-xs text-muted-foreground">Community name</Label>
            <p className="font-display text-xl font-semibold mt-1">{data.communityName}</p>
            <p className="text-xs text-muted-foreground mt-1">Cannot be changed · {data.sportType} · {data.city}</p>
          </div>
          <div className="text-right">
            <Badge variant="outline" className="inline-flex items-center gap-1">
              <Users className="h-3.5 w-3.5" /> {data.memberCount} members
            </Badge>
          </div>
        </div>
      </div>

      <form onSubmit={handleSave} className="rounded-lg border border-border bg-card p-6 space-y-5">
        <h2 className="font-display font-semibold">Contact details</h2>
        <Field label="Your name" required>
          <Input value={form.displayName} onChange={(e) => setForm({ ...form, displayName: e.target.value })} />
        </Field>
        <Field label="Address">
          <Input value={form.address} onChange={(e) => setForm({ ...form, address: e.target.value })} placeholder={data.communityAddress} />
        </Field>
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <Field label="Phone number" required>
            <Input value={form.phoneNumber} onChange={(e) => setForm({ ...form, phoneNumber: e.target.value })} />
          </Field>
          <Field label="Email" required>
            <Input type="email" value={form.contactEmail} onChange={(e) => setForm({ ...form, contactEmail: e.target.value })} />
          </Field>
        </div>
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
          <Field label="Instagram page (optional)">
            <Input value={form.instagramUrl} onChange={(e) => setForm({ ...form, instagramUrl: e.target.value })} placeholder="https://instagram.com/..." />
          </Field>
          <Field label="Facebook page (optional)">
            <Input value={form.facebookUrl} onChange={(e) => setForm({ ...form, facebookUrl: e.target.value })} placeholder="https://facebook.com/..." />
          </Field>
        </div>
        <Button type="submit" disabled={saving} className="bg-foreground text-background">
          {saving ? "Saving..." : "Save profile"}
        </Button>
      </form>

      <section className="rounded-lg border border-border bg-card p-6 space-y-6">
        <h2 className="font-display font-semibold">KYC documents</h2>
        <p className="text-sm text-muted-foreground">Upload Aadhaar and PAN card images (JPG, PNG, or PDF, max 10MB).</p>
        <div className="grid grid-cols-1 sm:grid-cols-2 gap-6">
          <KycUpload
            label="Aadhaar card"
            imageUrl={kycImageUrl(profile.aadhaarImageUrl)}
            uploading={uploading === "aadhaar"}
            onUpload={(f) => handleUpload("aadhaar", f)}
          />
          <KycUpload
            label="PAN card"
            imageUrl={kycImageUrl(profile.panImageUrl)}
            uploading={uploading === "pan"}
            onUpload={(f) => handleUpload("pan", f)}
          />
        </div>
      </section>
    </div>
  );
}

function Field({ label, required, children }) {
  return (
    <div className="space-y-2">
      <Label className="text-xs font-medium">
        {label}
        {required && <span className="text-red-500 ml-0.5">*</span>}
      </Label>
      {children}
    </div>
  );
}

function KycUpload({ label, imageUrl, uploading, onUpload }) {
  return (
    <div className="space-y-3">
      <Label className="text-xs font-medium">{label}</Label>
      <div className="rounded-md border border-dashed border-border bg-secondary/20 p-4 min-h-[140px] flex flex-col items-center justify-center gap-3">
        {imageUrl ? (
          <a href={imageUrl} target="_blank" rel="noreferrer" className="text-sm text-teal-500 inline-flex items-center gap-1">
            <ImageIcon className="h-4 w-4" /> View uploaded file
          </a>
        ) : (
          <p className="text-xs text-muted-foreground">No file uploaded</p>
        )}
        <label className="cursor-pointer">
          <input
            type="file"
            accept="image/jpeg,image/png,image/webp,application/pdf"
            className="hidden"
            onChange={(e) => onUpload(e.target.files?.[0])}
          />
          <Button type="button" variant="outline" size="sm" disabled={uploading} asChild>
            <span><Upload className="h-4 w-4 mr-1" />{uploading ? "Uploading..." : "Upload"}</span>
          </Button>
        </label>
      </div>
    </div>
  );
}
