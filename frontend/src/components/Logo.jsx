import { Link } from "react-router-dom";

export const Logo = ({ to = "/" }) => (
  <Link to={to} data-testid="logo-link" className="flex items-center gap-2 group">
    <div className="relative h-8 w-8 rounded-lg bg-gradient-to-br from-teal-400 to-blue-600 flex items-center justify-center shadow-sm">
      <svg viewBox="0 0 24 24" className="h-4 w-4 text-white" fill="none" stroke="currentColor" strokeWidth="2.5">
        <path strokeLinecap="round" strokeLinejoin="round" d="M5 3v18l7-5 7 5V3z" />
      </svg>
      <span className="absolute -right-0.5 -top-0.5 h-2 w-2 rounded-full bg-teal-300 ring-2 ring-background" />
    </div>
    <span className="font-display font-bold tracking-tight text-lg">
      Play<span className="text-teal-500 dark:text-teal-400">District</span>
    </span>
  </Link>
);
