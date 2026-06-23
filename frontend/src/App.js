import { BrowserRouter, Routes, Route } from "react-router-dom";
import { ThemeProvider } from "@/components/ThemeProvider";
import { Toaster } from "@/components/ui/sonner";
import { Navbar } from "@/components/Navbar";
import { Footer } from "@/components/Footer";
import Landing from "@/pages/Landing";
import Login from "@/pages/Login";
import Communities from "@/pages/Communities";
import CommunityDetails from "@/pages/CommunityDetails";
import Games from "@/pages/Games";
import BookGame from "@/pages/BookGame";
import Waitlist from "@/pages/Waitlist";
import MemberDashboard from "@/pages/MemberDashboard";
import AdminLayout from "@/pages/AdminLayout";
import AdminDashboard from "@/pages/AdminDashboard";
import CreateGame from "@/pages/CreateGame";
import BookingManagement from "@/pages/BookingManagement";
import Analytics from "@/pages/Analytics";
import "@/App.css";

function PublicShell({ children }) {
  return (
    <>
      <Navbar />
      <main className="min-h-[calc(100vh-4rem)]">{children}</main>
      <Footer />
    </>
  );
}

function App() {
  return (
    <ThemeProvider>
      <div className="App font-sans">
        <BrowserRouter>
          <Routes>
            <Route path="/" element={<PublicShell><Landing /></PublicShell>} />
            <Route path="/login" element={<Login />} />
            <Route path="/communities" element={<PublicShell><Communities /></PublicShell>} />
            <Route path="/communities/:id" element={<PublicShell><CommunityDetails /></PublicShell>} />
            <Route path="/games" element={<PublicShell><Games /></PublicShell>} />
            <Route path="/games/:id/book" element={<PublicShell><BookGame /></PublicShell>} />
            <Route path="/games/:id/waitlist" element={<PublicShell><Waitlist /></PublicShell>} />
            <Route path="/dashboard" element={<PublicShell><MemberDashboard /></PublicShell>} />
            <Route path="/admin" element={<AdminLayout />}>
              <Route index element={<AdminDashboard />} />
              <Route path="games/new" element={<CreateGame />} />
              <Route path="bookings" element={<BookingManagement />} />
              <Route path="analytics" element={<Analytics />} />
            </Route>
          </Routes>
        </BrowserRouter>
        <Toaster position="top-right" />
      </div>
    </ThemeProvider>
  );
}

export default App;
