import { ThemeProvider as NextThemesProvider } from "next-themes";

export const ThemeProvider = ({ children }) => (
  <NextThemesProvider attribute="class" defaultTheme="dark" enableSystem={false} disableTransitionOnChange>
    {children}
  </NextThemesProvider>
);
