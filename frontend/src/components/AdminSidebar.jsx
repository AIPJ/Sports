import { NavLink, Link, useNavigate } from "react-router-dom";
import { Logo } from "./Logo";
import { ThemeToggle } from "./ThemeToggle";
import { useAuth } from "@/context/AuthContext";
import { LayoutDashboard, Plus, ListChecks, BarChart3, ArrowLeft, LogOut, UserCircle } from "lucide-react";
import { Button } from "./ui/button";

const items = [
  { to: "/admin", label: "Dashboard", icon: LayoutDashboard, end: true, testid: "admin-nav-dashboard" },
  { to: "/admin/games/new", label: "Create Game", icon: Plus, testid: "admin-nav-create-game" },
  { to: "/admin/profile", label: "My Profile", icon: UserCircle, testid: "admin-nav-profile" },
  { to: "/admin/bookings", label: "Bookings", icon: ListChecks, testid: "admin-nav-bookings" },
  { to: "/admin/analytics", label: "Analytics", icon: BarChart3, testid: "admin-nav-analytics" },
];

export const AdminSidebar = () => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const handleLogout = async () => {
    await logout();
    navigate("/login");
  };

  return (
  <aside className="hidden lg:flex flex-col w-64 border-r border-border bg-card/40 sticky top-0 h-screen">
    <div className="px-6 h-16 flex items-center border-b border-border"><Logo /></div>
    <nav className="flex-1 p-4 space-y-1">
      <p className="text-label px-3 pb-2 pt-2">Admin Panel</p>
      {items.map((it) => (
        <NavLink
          key={it.to}
          to={it.to}
          end={it.end}
          data-testid={it.testid}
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
      {user && <p className="text-xs text-muted-foreground truncate px-1">{user.fullName}</p>}
      <Link to="/" data-testid="admin-back-to-app-link" className="flex items-center gap-2 text-sm text-muted-foreground hover:text-foreground">
        <ArrowLeft className="h-4 w-4" /> Back to app
      </Link>
      <Button variant="outline" size="sm" className="w-full" onClick={handleLogout}>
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

export const AdminMobileBar = () => (
  <div className="lg:hidden glass sticky top-0 z-40 px-4 h-14 flex items-center justify-between border-b border-border">
    <Logo />
    <div className="flex items-center gap-2"><ThemeToggle /></div>
  </div>
);
