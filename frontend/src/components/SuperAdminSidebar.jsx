import { NavLink, Link } from "react-router-dom";
import { Logo } from "./Logo";
import { ThemeToggle } from "./ThemeToggle";
import { useAuth } from "@/context/AuthContext";
import { LayoutDashboard, Building2, Wallet, ClipboardCheck, LogOut, ArrowLeft } from "lucide-react";
import { Button } from "./ui/button";

const items = [
  { to: "/platform", label: "Overview", icon: LayoutDashboard, end: true },
  { to: "/platform/communities", label: "Communities", icon: Building2 },
  { to: "/platform/collections", label: "Collections", icon: Wallet },
  { to: "/platform/attendance", label: "Attendance", icon: ClipboardCheck },
];

export const SuperAdminSidebar = () => {
  const { user, logout } = useAuth();

  return (
    <aside className="hidden lg:flex flex-col w-64 border-r border-border bg-card/40 sticky top-0 h-screen">
      <div className="px-6 h-16 flex items-center border-b border-border"><Logo /></div>
      <div className="px-4 py-3 border-b border-border">
        <p className="text-label">Platform Master</p>
        <p className="text-sm font-medium truncate">{user?.fullName}</p>
        <p className="text-xs text-muted-foreground truncate">{user?.email}</p>
      </div>
      <nav className="flex-1 p-4 space-y-1">
        {items.map((it) => (
          <NavLink
            key={it.to}
            to={it.to}
            end={it.end}
            className={({ isActive }) =>
              `flex items-center gap-3 px-3 py-2 text-sm font-medium rounded-md transition-colors ${
                isActive ? "bg-secondary text-foreground" : "text-muted-foreground hover:bg-secondary/60 hover:text-foreground"
              }`
            }
          >
            <it.icon className="h-4 w-4" />
            {it.label}
          </NavLink>
        ))}
      </nav>
      <div className="p-4 border-t border-border space-y-3">
        <Link to="/" className="flex items-center gap-2 text-sm text-muted-foreground hover:text-foreground">
          <ArrowLeft className="h-4 w-4" /> Back to app
        </Link>
        <Button variant="outline" size="sm" className="w-full" onClick={() => logout()}>
          <LogOut className="h-4 w-4 mr-2" /> Sign out
        </Button>
        <div className="flex items-center justify-between">
          <span className="text-xs text-muted-foreground">Theme</span>
          <ThemeToggle />
        </div>
      </div>
    </aside>
  );
};

export const SuperAdminMobileBar = () => (
  <div className="lg:hidden glass sticky top-0 z-40 px-4 h-14 flex items-center justify-between border-b border-border">
    <Logo />
    <ThemeToggle />
  </div>
);
