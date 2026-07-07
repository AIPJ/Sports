import { useEffect, useState } from "react";
import { Link, useSearchParams } from "react-router-dom";
import { communitiesApi } from "@/lib/api/communities";
import { SPORTS } from "@/lib/constants/sports";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { Select, SelectTrigger, SelectValue, SelectContent, SelectItem } from "@/components/ui/select";
import { Dialog, DialogContent, DialogHeader, DialogTitle } from "@/components/ui/dialog";
import { Badge } from "@/components/ui/badge";
import { Plus, Search, Users, MapPin } from "lucide-react";
import { toast } from "sonner";

const SPORT_API_MAP = {
  badminton: "Badminton", cricket: "Cricket", football: "Football",
  basketball: "Basketball", tennis: "Tennis", volleyball: "Volleyball",
};

export default function PlatformCommunities() {
  const [searchParams, setSearchParams] = useSearchParams();
  const [communities, setCommunities] = useState([]);
  const [q, setQ] = useState("");
  const [loading, setLoading] = useState(true);
  const [createOpen, setCreateOpen] = useState(searchParams.get("create") === "1");
  const [saving, setSaving] = useState(false);
  const [form, setForm] = useState({
    name: "", description: "", sportType: "Badminton", city: "", address: "", visibility: "Public",
    adminFirstName: "", adminLastName: "", adminEmail: "", adminPassword: "", adminPhone: "",
  });

  const load = () => {
    setLoading(true);
    communitiesApi.list({ pageSize: 100, search: q || undefined })
      .then((data) => setCommunities(data.items || []))
      .catch((e) => toast.error(e.message))
      .finally(() => setLoading(false));
  };

  useEffect(() => { load(); }, []);

  const handleCreate = async (e) => {
    e.preventDefault();
    if (!form.name || !form.city) return toast.error("Name and city are required");
    if (!form.adminFirstName || !form.adminEmail || !form.adminPassword)
      return toast.error("Community admin name, email, and password are required");
    if (form.adminPassword.length < 8) return toast.error("Admin password must be at least 8 characters");
    setSaving(true);
    try {
      const result = await communitiesApi.create({
        name: form.name,
        description: form.description,
        logoUrl: null,
        sportType: form.sportType,
        city: form.city,
        address: form.address,
        latitude: null,
        longitude: null,
        visibility: form.visibility,
        adminFirstName: form.adminFirstName,
        adminLastName: form.adminLastName || null,
        adminEmail: form.adminEmail,
        adminPassword: form.adminPassword,
        adminPhoneNumber: form.adminPhone || null,
      });
      const adminEmail = result.adminAccount?.email || result.AdminAccount?.email;
      toast.success(
        adminEmail
          ? `Community created. Admin login: ${adminEmail}`
          : "Community created"
      );
      setCreateOpen(false);
      setSearchParams({});
      setForm({
        name: "", description: "", sportType: "Badminton", city: "", address: "", visibility: "Public",
        adminFirstName: "", adminLastName: "", adminEmail: "", adminPassword: "", adminPhone: "",
      });
      load();
    } catch (err) {
      toast.error(err.message);
    } finally {
      setSaving(false);
    }
  };

  const filtered = communities.filter((c) =>
    !q || `${c.name} ${c.city} ${c.sportType}`.toLowerCase().includes(q.toLowerCase())
  );

  return (
    <div className="p-4 sm:p-6 lg:p-10 space-y-6" data-testid="platform-communities">
      <div className="flex flex-col sm:flex-row sm:items-center justify-between gap-4">
        <div>
          <p className="text-label">Platform Master</p>
          <h1 className="font-display text-3xl font-semibold tracking-tighter">All communities</h1>
        </div>
        <Button onClick={() => setCreateOpen(true)} className="bg-foreground text-background">
          <Plus className="h-4 w-4" /> Create community
        </Button>
      </div>

      <div className="relative max-w-md">
        <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
        <Input className="pl-9" placeholder="Search communities..." value={q} onChange={(e) => setQ(e.target.value)} />
      </div>

      {loading ? (
        <p className="text-muted-foreground">Loading...</p>
      ) : (
        <div className="rounded-lg border border-border bg-card divide-y divide-border">
          {filtered.length === 0 ? (
            <p className="p-8 text-center text-muted-foreground">No communities yet. Create your first one.</p>
          ) : (
            filtered.map((c) => (
              <Link
                key={c.id}
                to={`/platform/communities/${c.id}`}
                className="flex items-center gap-4 p-5 hover:bg-secondary/30 transition-colors"
              >
                <div className="h-12 w-12 rounded-md bg-secondary flex items-center justify-center text-lg shrink-0">
                  {c.sportType?.[0] || "C"}
                </div>
                <div className="flex-1 min-w-0">
                  <p className="font-medium truncate">{c.name}</p>
                  <p className="text-xs text-muted-foreground inline-flex items-center gap-1">
                    <MapPin className="h-3 w-3" />{c.city} · {c.sportType}
                  </p>
                </div>
                <div className="text-right shrink-0 space-y-1">
                  <p className="text-sm inline-flex items-center gap-1"><Users className="h-3.5 w-3.5" />{c.memberCount}</p>
                  <Badge variant="outline">{c.visibility}</Badge>
                </div>
              </Link>
            ))
          )}
        </div>
      )}

      <Dialog open={createOpen} onOpenChange={setCreateOpen}>
        <DialogContent className="max-w-lg">
          <DialogHeader>
            <DialogTitle>Create new community</DialogTitle>
          </DialogHeader>
          <form onSubmit={handleCreate} className="space-y-4">
            <div className="space-y-2">
              <Label>Community name</Label>
              <Input value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} required />
            </div>
            <div className="space-y-2">
              <Label>Description</Label>
              <Textarea value={form.description} onChange={(e) => setForm({ ...form, description: e.target.value })} rows={3} />
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div className="space-y-2">
                <Label>Sport</Label>
                <Select value={form.sportType} onValueChange={(v) => setForm({ ...form, sportType: v })}>
                  <SelectTrigger><SelectValue /></SelectTrigger>
                  <SelectContent>
                    {Object.entries(SPORT_API_MAP).map(([id, name]) => (
                      <SelectItem key={id} value={name}>{name}</SelectItem>
                    ))}
                  </SelectContent>
                </Select>
              </div>
              <div className="space-y-2">
                <Label>Visibility</Label>
                <Select value={form.visibility} onValueChange={(v) => setForm({ ...form, visibility: v })}>
                  <SelectTrigger><SelectValue /></SelectTrigger>
                  <SelectContent>
                    <SelectItem value="Public">Public</SelectItem>
                    <SelectItem value="Private">Private</SelectItem>
                  </SelectContent>
                </Select>
              </div>
            </div>
            <div className="grid grid-cols-2 gap-4">
              <div className="space-y-2">
                <Label>City</Label>
                <Input value={form.city} onChange={(e) => setForm({ ...form, city: e.target.value })} required />
              </div>
              <div className="space-y-2">
                <Label>Address</Label>
                <Input value={form.address} onChange={(e) => setForm({ ...form, address: e.target.value })} />
              </div>
            </div>

            <div className="border-t border-border pt-4 space-y-4">
              <p className="text-sm font-medium">Community admin login</p>
              <p className="text-xs text-muted-foreground">
                This person will log in as Community Admin to create games and manage this community.
              </p>
              <div className="grid grid-cols-2 gap-4">
                <div className="space-y-2">
                  <Label>Admin first name *</Label>
                  <Input value={form.adminFirstName} onChange={(e) => setForm({ ...form, adminFirstName: e.target.value })} required />
                </div>
                <div className="space-y-2">
                  <Label>Admin last name</Label>
                  <Input value={form.adminLastName} onChange={(e) => setForm({ ...form, adminLastName: e.target.value })} />
                </div>
              </div>
              <div className="grid grid-cols-2 gap-4">
                <div className="space-y-2">
                  <Label>Admin email *</Label>
                  <Input type="email" value={form.adminEmail} onChange={(e) => setForm({ ...form, adminEmail: e.target.value })} required />
                </div>
                <div className="space-y-2">
                  <Label>Admin phone</Label>
                  <Input value={form.adminPhone} onChange={(e) => setForm({ ...form, adminPhone: e.target.value.replace(/\D/g, "").slice(0, 10) })} />
                </div>
              </div>
              <div className="space-y-2">
                <Label>Admin password *</Label>
                <Input type="password" value={form.adminPassword} onChange={(e) => setForm({ ...form, adminPassword: e.target.value })} required minLength={8} />
              </div>
            </div>

            <Button type="submit" disabled={saving} className="w-full">
              {saving ? "Creating..." : "Create community"}
            </Button>
          </form>
        </DialogContent>
      </Dialog>
    </div>
  );
}
