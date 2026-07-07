import { Navbar } from "@/components/Navbar";
import { Footer } from "@/components/Footer";
import { MemberSidebar } from "@/components/MemberSidebar";

export function MemberShell({ children }) {
  return (
    <>
      <Navbar />
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 flex min-h-[calc(100vh-4rem)]">
        <MemberSidebar />
        <main className="flex-1 py-10 min-w-0">{children}</main>
      </div>
      <Footer />
    </>
  );
}
