import { Outlet } from "react-router-dom";
import { SuperAdminSidebar, SuperAdminMobileBar } from "@/components/SuperAdminSidebar";

export default function SuperAdminLayout() {
  return (
    <div className="flex min-h-screen bg-background">
      <SuperAdminSidebar />
      <div className="flex-1 flex flex-col min-w-0">
        <SuperAdminMobileBar />
        <main className="flex-1">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
