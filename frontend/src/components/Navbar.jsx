import { Link, NavLink, useLocation, useNavigate } from "react-router-dom";
import { Logo } from "./Logo";
import { ThemeToggle } from "./ThemeToggle";
import { Button } from "./ui/button";
import { Menu, X, UserCircle, LogOut } from "lucide-react";
import { useState } from "react";
import { useAuth } from "@/context/AuthContext";

export const Navbar = () => {
  const [open, setOpen] = useState(false);
  const { pathname } = useLocation();
  const navigate = useNavigate();
  const { user, isAuthenticated, isMember, isCommunityAdmin, isSuperAdmin, logout } = useAuth();

  if (pathname.startsWith("/admin") || pathname.startsWith("/platform")) return null;

  const profilePath = isCommunityAdmin ? "/admin/profile" : isSuperAdmin ? "/platform" : "/profile";

  const navLinks = [
    { to: "/communities", label: "Communities" },
    { to: "/games", label: "Games" },
    ...(isMember
      ? [
          { to: "/dashboard", label: "My Activity" },
          { to: "/profile", label: "Profile" },
        ]
      : []),
    ...(isCommunityAdmin ? [{ to: "/admin", label: "Admin Panel" }] : []),
    ...(isSuperAdmin ? [{ to: "/platform", label: "Platform" }] : []),
    ...(!isAuthenticated ? [{ to: "/admin", label: "For Admins" }] : []),
  ];

  const handleLogout = async () => {
    await logout();
    navigate("/login");
  };

  const displayName = user?.fullName?.trim() || "Account";

  return (
    <header className="glass sticky top-0 z-50 w-full">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 h-16 flex items-center justify-between">
        <div className="flex items-center gap-8">
          <Logo />
          <nav className="hidden md:flex items-center gap-1">
            {navLinks.map((l) => (
              <NavLink
                key={l.to}
                to={l.to}
                data-testid={`nav-${l.to.replace(/\//g, "").replace("admin", "admin")}-link`}
                className={({ isActive }) =>
                  `px-3 py-2 text-sm font-medium rounded-md transition-colors ${
                    isActive ? "text-foreground bg-secondary" : "text-muted-foreground hover:text-foreground"
                  }`
                }
              >
                {l.label}
              </NavLink>
            ))}
          </nav>
        </div>
        <div className="flex items-center gap-2">
          <ThemeToggle />
          {isAuthenticated ? (
            <>
              {(isCommunityAdmin || isSuperAdmin) ? (
                <Link
                  to={isCommunityAdmin ? "/admin" : "/platform"}
                  className="hidden sm:inline-flex items-center gap-2 text-sm text-muted-foreground hover:text-foreground px-2"
                >
                  <UserCircle className="h-4 w-4" />
                  <span className="max-w-[120px] truncate">{displayName}</span>
                </Link>
              ) : (
                <Link to={profilePath} className="hidden sm:inline-flex items-center gap-2 text-sm text-muted-foreground hover:text-foreground px-2">
                  <UserCircle className="h-4 w-4" />
                  <span className="max-w-[120px] truncate">{displayName}</span>
                </Link>
              )}
              <Button
                data-testid="navbar-logout-button"
                variant="outline"
                size="sm"
                onClick={handleLogout}
                className="hidden sm:inline-flex gap-1.5"
              >
                <LogOut className="h-3.5 w-3.5" /> Log out
              </Button>
            </>
          ) : (
            <>
              <Link to="/login" className="hidden sm:block">
                <Button data-testid="navbar-signin-button" variant="ghost" size="sm">
                  Sign in
                </Button>
              </Link>
              <Link to="/login">
                <Button data-testid="navbar-getstarted-button" size="sm" className="bg-foreground text-background hover:bg-foreground/90">
                  Get started
                </Button>
              </Link>
            </>
          )}
          <button
            data-testid="mobile-menu-toggle"
            className="md:hidden inline-flex h-9 w-9 items-center justify-center rounded-md border border-border"
            onClick={() => setOpen(!open)}
            aria-label="Menu"
          >
            {open ? <X className="h-4 w-4" /> : <Menu className="h-4 w-4" />}
          </button>
        </div>
      </div>
      {open && (
        <div className="md:hidden border-t border-border bg-background">
          <div className="px-4 py-3 flex flex-col gap-1">
            {navLinks.map((l) => (
              <Link
                key={l.to}
                to={l.to}
                onClick={() => setOpen(false)}
                className="px-3 py-2 text-sm font-medium rounded-md hover:bg-secondary"
              >
                {l.label}
              </Link>
            ))}
            {isAuthenticated ? (
              <button
                onClick={() => {
                  setOpen(false);
                  handleLogout();
                }}
                className="px-3 py-2 text-sm font-medium rounded-md hover:bg-secondary text-left text-muted-foreground"
              >
                Log out
              </button>
            ) : (
              <Link to="/login" onClick={() => setOpen(false)} className="px-3 py-2 text-sm font-medium rounded-md hover:bg-secondary">
                Sign in
              </Link>
            )}
          </div>
        </div>
      )}
    </header>
  );
};
