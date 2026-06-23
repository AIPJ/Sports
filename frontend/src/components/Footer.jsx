import { Logo } from "./Logo";

export const Footer = () => (
  <footer className="border-t border-border bg-card/40">
    <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12 grid grid-cols-2 md:grid-cols-5 gap-8">
      <div className="col-span-2 space-y-4">
        <Logo />
        <p className="text-sm text-muted-foreground max-w-xs">
          Find your sport. Find your people. PlayDistrict makes booking, paying and showing up effortless.
        </p>
      </div>
      {[
        { title: "Product", items: ["Communities", "Games", "Pricing", "Mobile App"] },
        { title: "Admins", items: ["Create Community", "Booking Mgmt", "Analytics", "Payments"] },
        { title: "Company", items: ["About", "Press", "Careers", "Contact"] },
      ].map((col) => (
        <div key={col.title}>
          <p className="text-label mb-3">{col.title}</p>
          <ul className="space-y-2">
            {col.items.map((i) => (
              <li key={i}>
                <a href="#" className="text-sm text-muted-foreground hover:text-foreground transition-colors">{i}</a>
              </li>
            ))}
          </ul>
        </div>
      ))}
    </div>
    <div className="border-t border-border">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-4 flex flex-col sm:flex-row items-center justify-between gap-2">
        <p className="text-xs text-muted-foreground">© 2026 PlayDistrict. All rights reserved.</p>
        <p className="text-xs text-muted-foreground font-mono">v1.0 · prototype</p>
      </div>
    </div>
  </footer>
);
