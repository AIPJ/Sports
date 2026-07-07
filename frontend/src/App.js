import { BrowserRouter, Routes, Route } from "react-router-dom";
import { ThemeProvider } from "@/components/ThemeProvider";
import { AuthProvider } from "@/context/AuthContext";
import { ProtectedRoute } from "@/components/ProtectedRoute";
import { Toaster } from "@/components/ui/sonner";
import { Navbar } from "@/components/Navbar";
import { Footer } from "@/components/Footer";
import { MemberShell } from "@/components/MemberShell";
import Landing from "@/pages/Landing";
import Login from "@/pages/Login";
import ForgotPassword from "@/pages/ForgotPassword";
import Communities from "@/pages/Communities";
import CommunityDetails from "@/pages/CommunityDetails";
import Games from "@/pages/Games";
import BookGame from "@/pages/BookGame";
import Waitlist from "@/pages/Waitlist";
import MemberDashboard from "@/pages/MemberDashboard";
import MemberProfile from "@/pages/MemberProfile";
import AdminLayout from "@/pages/AdminLayout";
import AdminDashboard from "@/pages/AdminDashboard";
import CreateGame from "@/pages/CreateGame";
import ManageEvent from "@/pages/ManageEvent";
import BookingManagement from "@/pages/BookingManagement";
import Analytics from "@/pages/Analytics";
import SuperAdminLayout from "@/pages/SuperAdminLayout";
import SuperAdminDashboard from "@/pages/SuperAdminDashboard";
import PlatformCommunities from "@/pages/PlatformCommunities";
import PlatformCommunityDetail from "@/pages/PlatformCommunityDetail";
import PlatformCollections from "@/pages/PlatformCollections";
import PlatformAttendance from "@/pages/PlatformAttendance";
import AdminProfile from "@/pages/AdminProfile";
import BookEventBatch from "@/pages/BookEventBatch";
import PaymentReturn from "@/pages/PaymentReturn";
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
      <AuthProvider>
      <div className="App font-sans">
        <BrowserRouter>
          <Routes>
            <Route path="/" element={<PublicShell><Landing /></PublicShell>} />
            <Route path="/login" element={<Login />} />
            <Route path="/forgot-password" element={<ForgotPassword />} />
            <Route path="/communities" element={<PublicShell><Communities /></PublicShell>} />
            <Route path="/communities/:id" element={<PublicShell><CommunityDetails /></PublicShell>} />
            <Route path="/games" element={<PublicShell><Games /></PublicShell>} />
            <Route path="/games/:id/book" element={<PublicShell><BookGame /></PublicShell>} />
            <Route path="/batches/:batchId/book" element={<PublicShell><BookEventBatch /></PublicShell>} />
            <Route path="/payment/return" element={<PublicShell><PaymentReturn /></PublicShell>} />
            <Route path="/games/:id/waitlist" element={<PublicShell><Waitlist /></PublicShell>} />
            <Route path="/batches/:batchId/waitlist" element={<PublicShell><Waitlist /></PublicShell>} />
            <Route path="/dashboard" element={<MemberShell><ProtectedRoute roles={["Member"]}><MemberDashboard /></ProtectedRoute></MemberShell>} />
            <Route path="/profile" element={<MemberShell><ProtectedRoute roles={["Member"]}><MemberProfile /></ProtectedRoute></MemberShell>} />
            <Route path="/platform" element={<ProtectedRoute roles={["SuperAdmin"]}><SuperAdminLayout /></ProtectedRoute>}>
              <Route index element={<SuperAdminDashboard />} />
              <Route path="communities" element={<PlatformCommunities />} />
              <Route path="communities/:id" element={<PlatformCommunityDetail />} />
              <Route path="collections" element={<PlatformCollections />} />
              <Route path="attendance" element={<PlatformAttendance />} />
            </Route>
            <Route path="/admin" element={<ProtectedRoute roles={["CommunityAdmin"]}><AdminLayout /></ProtectedRoute>}>
              <Route index element={<AdminDashboard />} />
              <Route path="games/new" element={<CreateGame />} />
              <Route path="games/:id/manage" element={<ManageEvent />} />
              <Route path="profile" element={<AdminProfile />} />
              <Route path="bookings" element={<BookingManagement />} />
              <Route path="analytics" element={<Analytics />} />
            </Route>
          </Routes>
        </BrowserRouter>
        <Toaster position="top-right" />
      </div>
      </AuthProvider>
    </ThemeProvider>
  );
}

export default App;
