import { NavLink } from "react-router-dom";
import { LayoutDashboard, UserCircle, Gamepad2, Users } from "lucide-react";

const items = [
  { to: "/dashboard", label: "My Activity", icon: LayoutDashboard, end: true },
  { to: "/profile", label: "Profile", icon: UserCircle },
  { to: "/games", label: "Find Games", icon: Gamepad2 },
  { to: "/communities", label: "Communities", icon: Users },
];

export function MemberSidebar() {
  return (
    <aside className="hidden lg:block w-56 shrink-0 border-r border-border pr-6 mr-6">
      <p className="text-label px-3 pb-2">Your account</p>
      <nav className="space-y-1">
        {items.map((it) => (
          <NavLink
            key={it.to}
            to={it.to}
            end={it.end}
            data-testid={`member-nav-${it.to.replace(/\//g, "") || "dashboard"}`}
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
    </aside>
  );
}
