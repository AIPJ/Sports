import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { communitiesApi } from "@/lib/api/communities";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { ArrowLeft, Users, MapPin, Wallet, ClipboardCheck, KeyRound } from "lucide-react";
import { toast } from "sonner";

export default function PlatformCommunityDetail() {
  const { id } = useParams();
  const [community, setCommunity] = useState(null);
  const [adminAccount, setAdminAccount] = useState(null);
  const [members, setMembers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [assigning, setAssigning] = useState(false);
  const [adminForm, setAdminForm] = useState({
    adminFirstName: "",
    adminLastName: "",
    adminEmail: "",
    adminPassword: "",
    adminPhone: "",
  });

  const load = () => {
    setLoading(true);
    Promise.all([
      communitiesApi.getPlatformDetail(id),
      communitiesApi.getMembers(id),
    ])
      .then(([detail, m]) => {
        setCommunity(detail.community || detail.Community);
        setAdminAccount(detail.adminAccount || detail.AdminAccount || null);
        setMembers(Array.isArray(m) ? m : (m.items || []));
      })
      .catch((e) => toast.error(e.message))
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    load();
  }, [id]);

  const handleAssignAdmin = async (e) => {
    e.preventDefault();
    if (!adminForm.adminFirstName || !adminForm.adminEmail || !adminForm.adminPassword) {
      return toast.error("Admin name, email, and password are required");
    }
    if (adminForm.adminPassword.length < 8) {
      return toast.error("Password must be at least 8 characters");
    }
    setAssigning(true);
    try {
      const result = await communitiesApi.assignAdmin(id, {
        adminFirstName: adminForm.adminFirstName,
        adminLastName: adminForm.adminLastName || null,
        adminEmail: adminForm.adminEmail,
        adminPassword: adminForm.adminPassword,
        adminPhoneNumber: adminForm.adminPhone || null,
      });
      const account = result.adminAccount || result.AdminAccount;
      toast.success(`Admin assigned. Login: ${account?.email}`);
      setAdminForm({ adminFirstName: "", adminLastName: "", adminEmail: "", adminPassword: "", adminPhone: "" });
      load();
    } catch (err) {
      toast.error(err.message || "Failed to assign admin");
    } finally {
      setAssigning(false);
    }
  };

  if (loading) return <div className="p-10 text-muted-foreground">Loading...</div>;
  if (!community) return <div className="p-10">Community not found</div>;

  return (
    <div className="p-4 sm:p-6 lg:p-10 space-y-6" data-testid="platform-community-detail">
      <Link to="/platform/communities" className="text-sm text-muted-foreground hover:text-foreground inline-flex items-center gap-1.5">
        <ArrowLeft className="h-4 w-4" /> All communities
      </Link>

      <div className="flex flex-col sm:flex-row sm:items-start justify-between gap-4">
        <div>
          <Badge className="mb-2">{community.sportType}</Badge>
          <h1 className="font-display text-3xl font-semibold tracking-tighter">{community.name}</h1>
          <p className="text-sm text-muted-foreground mt-1 inline-flex items-center gap-1">
            <MapPin className="h-3.5 w-3.5" />{community.city} · {community.address}
          </p>
        </div>
        <div className="text-right">
          <p className="text-2xl font-display font-semibold">{community.memberCount}</p>
          <p className="text-xs text-muted-foreground">members</p>
        </div>
      </div>

      <Tabs defaultValue="overview">
        <TabsList>
          <TabsTrigger value="overview">Overview</TabsTrigger>
          <TabsTrigger value="admin">Admin login</TabsTrigger>
          <TabsTrigger value="members">Members ({members.length})</TabsTrigger>
          <TabsTrigger value="collections">Collections</TabsTrigger>
          <TabsTrigger value="attendance">Attendance</TabsTrigger>
        </TabsList>

        <TabsContent value="overview" className="mt-4">
          <div className="rounded-lg border border-border bg-card p-6 space-y-3">
            <p className="text-sm">{community.description || "No description"}</p>
            <p className="text-xs text-muted-foreground">Visibility: {community.visibility}</p>
          </div>
        </TabsContent>

        <TabsContent value="admin" className="mt-4 space-y-6">
          {adminAccount ? (
            <div className="rounded-lg border border-teal-500/30 bg-teal-500/10 p-6 space-y-2">
              <p className="text-sm font-medium inline-flex items-center gap-2">
                <KeyRound className="h-4 w-4" /> Community admin can log in with:
              </p>
              <p className="text-sm"><span className="text-muted-foreground">Email:</span> <span className="font-mono font-medium">{adminAccount.email}</span></p>
              <p className="text-sm"><span className="text-muted-foreground">Name:</span> {adminAccount.fullName}</p>
              {adminAccount.phoneNumber && (
                <p className="text-sm"><span className="text-muted-foreground">Phone:</span> {adminAccount.phoneNumber}</p>
              )}
              <p className="text-xs text-muted-foreground pt-2">
                They should use Login → Community Admin at http://localhost:3000/login, then manage games at /admin.
              </p>
            </div>
          ) : (
            <div className="rounded-lg border border-amber-500/30 bg-amber-500/10 p-4 text-sm">
              No dedicated community admin yet. Assign one below so they can log in and manage this community.
            </div>
          )}

          <form onSubmit={handleAssignAdmin} className="rounded-lg border border-border bg-card p-6 space-y-4">
            <div>
              <h3 className="font-medium">{adminAccount ? "Replace community admin" : "Assign community admin"}</h3>
              <p className="text-xs text-muted-foreground mt-1">
                Creates a new login for this community. Share the email and password with the admin.
              </p>
            </div>
            <div className="grid grid-cols-1 sm:grid-cols-2 gap-4">
              <div className="space-y-2">
                <Label>First name *</Label>
                <Input value={adminForm.adminFirstName} onChange={(e) => setAdminForm({ ...adminForm, adminFirstName: e.target.value })} required />
              </div>
              <div className="space-y-2">
                <Label>Last name</Label>
                <Input value={adminForm.adminLastName} onChange={(e) => setAdminForm({ ...adminForm, adminLastName: e.target.value })} />
              </div>
              <div className="space-y-2">
                <Label>Email *</Label>
                <Input type="email" value={adminForm.adminEmail} onChange={(e) => setAdminForm({ ...adminForm, adminEmail: e.target.value })} required />
              </div>
              <div className="space-y-2">
                <Label>Phone</Label>
                <Input value={adminForm.adminPhone} onChange={(e) => setAdminForm({ ...adminForm, adminPhone: e.target.value.replace(/\D/g, "").slice(0, 10) })} />
              </div>
            </div>
            <div className="space-y-2">
              <Label>Password *</Label>
              <Input type="password" value={adminForm.adminPassword} onChange={(e) => setAdminForm({ ...adminForm, adminPassword: e.target.value })} required minLength={8} />
            </div>
            <Button type="submit" disabled={assigning}>
              {assigning ? "Saving..." : adminAccount ? "Assign new admin" : "Create admin login"}
            </Button>
          </form>
        </TabsContent>

        <TabsContent value="members" className="mt-4">
          <div className="rounded-lg border border-border bg-card divide-y divide-border">
            {members.length === 0 ? (
              <p className="p-6 text-sm text-muted-foreground">No members yet.</p>
            ) : (
              members.map((m) => (
                <div key={m.id} className="p-4 flex items-center gap-3">
                  <div className="h-9 w-9 rounded-full bg-secondary flex items-center justify-center">
                    <Users className="h-4 w-4" />
                  </div>
                  <div className="flex-1 min-w-0">
                    <p className="font-medium truncate">{m.fullName}</p>
                    <p className="text-xs text-muted-foreground truncate">{m.email}</p>
                  </div>
                  <Badge variant="outline">{m.role}</Badge>
                </div>
              ))
            )}
          </div>
        </TabsContent>

        <TabsContent value="collections" className="mt-4">
          <PlaceholderPanel
            icon={Wallet}
            title="Payment collections"
            desc="Per-community Razorpay collections and revenue will appear here. Use community admin booking management for now."
          />
        </TabsContent>

        <TabsContent value="attendance" className="mt-4">
          <PlaceholderPanel
            icon={ClipboardCheck}
            title="Attendance tracking"
            desc="Event check-in and attendance rates per community will be surfaced here once the attendance module is connected."
          />
        </TabsContent>
      </Tabs>
    </div>
  );
}

function PlaceholderPanel({ icon: Icon, title, desc }) {
  return (
    <div className="rounded-lg border border-dashed border-border bg-card/40 p-10 text-center">
      <Icon className="h-8 w-8 mx-auto text-muted-foreground mb-3" />
      <p className="font-display font-semibold">{title}</p>
      <p className="text-sm text-muted-foreground mt-1 max-w-md mx-auto">{desc}</p>
    </div>
  );
}
