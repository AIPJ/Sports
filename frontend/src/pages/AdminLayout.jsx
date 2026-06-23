import { Outlet } from "react-router-dom";
import { AdminSidebar, AdminMobileBar } from "@/components/AdminSidebar";

export default function AdminLayout() {
  return (
    <div className="flex min-h-screen bg-background">
      <AdminSidebar />
      <div className="flex-1 flex flex-col min-w-0">
        <AdminMobileBar />
        <main className="flex-1">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
