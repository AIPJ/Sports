import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { Button } from "@/components/ui/button";
import { Logo } from "@/components/Logo";
import { ThemeToggle } from "@/components/ThemeToggle";
import { InputOTP, InputOTPGroup, InputOTPSlot, InputOTPSeparator } from "@/components/ui/input-otp";
import { ArrowLeft, Phone, ShieldCheck, User, Users } from "lucide-react";
import { toast } from "sonner";

export default function Login() {
  const navigate = useNavigate();
  const [step, setStep] = useState("role"); // role | phone | otp
  const [role, setRole] = useState(null);
  const [phone, setPhone] = useState("");
  const [otp, setOtp] = useState("");
  const [loading, setLoading] = useState(false);

  const handleSendOtp = (e) => {
    e.preventDefault();
    if (phone.length < 10) return toast.error("Enter a valid 10-digit phone number");
    setLoading(true);
    setTimeout(() => {
      setLoading(false);
      setStep("otp");
      toast.success("OTP sent — use any 6 digits (mock)");
    }, 700);
  };

  const handleVerify = () => {
    if (otp.length !== 6) return toast.error("Enter the 6-digit OTP");
    setLoading(true);
    setTimeout(() => {
      setLoading(false);
      toast.success(`Welcome${role === "admin" ? ", Admin" : ""}!`);
      navigate(role === "admin" ? "/admin" : "/dashboard");
    }, 600);
  };

  return (
    <div className="min-h-screen flex flex-col" data-testid="login-page">
      <header className="px-4 sm:px-6 lg:px-8 h-16 flex items-center justify-between border-b border-border">
        <Logo />
        <ThemeToggle />
      </header>
      <main className="flex-1 flex items-center justify-center px-4 py-10 pd-gradient relative">
        <div className="absolute inset-0 grid-pattern opacity-40" />
        <div className="relative w-full max-w-md">
          {step !== "role" && (
            <button
              data-testid="login-back-button"
              onClick={() => (step === "phone" ? setStep("role") : setStep("phone"))}
              className="mb-4 inline-flex items-center gap-1.5 text-sm text-muted-foreground hover:text-foreground"
            >
              <ArrowLeft className="h-4 w-4" /> Back
            </button>
          )}

          <div className="rounded-xl border border-border bg-card p-8 shadow-sm space-y-6">
            {step === "role" && (
              <>
                <div className="space-y-2">
                  <p className="text-label">Step 1 of 3</p>
                  <h1 className="font-display text-3xl font-semibold tracking-tight">Welcome back</h1>
                  <p className="text-sm text-muted-foreground">How will you be using PlayDistrict today?</p>
                </div>
                <div className="grid grid-cols-1 gap-3">
                  {[
                    { id: "member", icon: User, title: "I'm a Player", desc: "Find games, book slots, join waitlists" },
                    { id: "admin", icon: Users, title: "I'm a Community Admin", desc: "Create games, manage bookings, see analytics" },
                  ].map((r) => (
                    <button
                      key={r.id}
                      data-testid={`role-${r.id}-button`}
                      onClick={() => { setRole(r.id); setStep("phone"); }}
                      className="text-left rounded-lg border border-border bg-card p-4 transition-all hover:border-teal-500/50 hover:bg-secondary/30 flex items-start gap-3"
                    >
                      <div className="h-10 w-10 rounded-md bg-secondary flex items-center justify-center shrink-0">
                        <r.icon className="h-5 w-5 text-teal-500" />
                      </div>
                      <div>
                        <h3 className="font-medium">{r.title}</h3>
                        <p className="text-xs text-muted-foreground">{r.desc}</p>
                      </div>
                    </button>
                  ))}
                </div>
              </>
            )}

            {step === "phone" && (
              <form onSubmit={handleSendOtp} className="space-y-6">
                <div className="space-y-2">
                  <p className="text-label">Step 2 of 3</p>
                  <h1 className="font-display text-3xl font-semibold tracking-tight">Enter your number</h1>
                  <p className="text-sm text-muted-foreground">We'll send you a 6-digit verification code.</p>
                </div>
                <div className="space-y-2">
                  <label className="text-xs font-medium text-muted-foreground" htmlFor="phone">Phone number</label>
                  <div className="flex items-center gap-2 rounded-md border border-border bg-card px-3 h-12 focus-within:ring-2 focus-within:ring-ring focus-within:border-ring">
                    <Phone className="h-4 w-4 text-muted-foreground" />
                    <span className="text-sm font-mono text-muted-foreground">+91</span>
                    <input
                      id="phone"
                      data-testid="login-phone-input"
                      type="tel"
                      inputMode="numeric"
                      maxLength={10}
                      value={phone}
                      onChange={(e) => setPhone(e.target.value.replace(/\D/g, ""))}
                      placeholder="98765 43210"
                      className="flex-1 bg-transparent outline-none text-base"
                    />
                  </div>
                </div>
                <Button data-testid="login-send-otp-button" type="submit" disabled={loading} className="w-full h-12 bg-foreground text-background hover:bg-foreground/90">
                  {loading ? "Sending..." : "Send OTP"}
                </Button>
                <p className="text-xs text-muted-foreground text-center inline-flex items-center justify-center gap-1.5 w-full">
                  <ShieldCheck className="h-3 w-3" /> Mock OTP — no real SMS will be sent.
                </p>
              </form>
            )}

            {step === "otp" && (
              <div className="space-y-6">
                <div className="space-y-2">
                  <p className="text-label">Step 3 of 3</p>
                  <h1 className="font-display text-3xl font-semibold tracking-tight">Enter the code</h1>
                  <p className="text-sm text-muted-foreground">Sent to <span className="font-mono text-foreground">+91 {phone}</span>. Use any 6 digits.</p>
                </div>
                <div className="flex justify-center" data-testid="login-otp-input">
                  <InputOTP maxLength={6} value={otp} onChange={setOtp}>
                    <InputOTPGroup>
                      <InputOTPSlot index={0} /><InputOTPSlot index={1} /><InputOTPSlot index={2} />
                    </InputOTPGroup>
                    <InputOTPSeparator />
                    <InputOTPGroup>
                      <InputOTPSlot index={3} /><InputOTPSlot index={4} /><InputOTPSlot index={5} />
                    </InputOTPGroup>
                  </InputOTP>
                </div>
                <Button data-testid="login-verify-button" onClick={handleVerify} disabled={loading || otp.length !== 6} className="w-full h-12 bg-foreground text-background hover:bg-foreground/90">
                  {loading ? "Verifying..." : "Verify & continue"}
                </Button>
                <button data-testid="login-resend-button" onClick={() => toast.success("New OTP sent (mock)")} className="text-xs text-muted-foreground hover:text-foreground w-full text-center">
                  Didn't get it? Resend code
                </button>
              </div>
            )}
          </div>
          <p className="text-xs text-muted-foreground text-center mt-6">
            By continuing you agree to our <a href="#" className="underline hover:text-foreground">Terms</a> & <a href="#" className="underline hover:text-foreground">Privacy</a>.
          </p>
        </div>
      </main>
    </div>
  );
}
