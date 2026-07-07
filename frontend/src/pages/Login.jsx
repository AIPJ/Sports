import { useState, useEffect } from "react";
import { useNavigate, useLocation, Link, Navigate } from "react-router-dom";
import { useAuth } from "@/context/AuthContext";
import { getHomeRouteForRole } from "@/lib/api/auth";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Logo } from "@/components/Logo";
import { ThemeToggle } from "@/components/ThemeToggle";
import { InputOTP, InputOTPGroup, InputOTPSlot, InputOTPSeparator } from "@/components/ui/input-otp";
import { ArrowLeft, Phone, ShieldCheck, User, Users, Crown, Mail, Lock } from "lucide-react";
import { toast } from "sonner";

const ROLES = [
  { id: "member", icon: User, title: "I'm a Player", desc: "Find games, book slots, join waitlists", auth: "otp" },
  { id: "communityadmin", icon: Users, title: "Community Admin", desc: "Create games, manage bookings, see analytics", auth: "email" },
  { id: "superadmin", icon: Crown, title: "Platform Master", desc: "Create communities, view all collections & attendance", auth: "email" },
];

export default function Login() {
  const navigate = useNavigate();
  const location = useLocation();
  const { loginWithPassword, sendOtp, verifyOtp, isAuthenticated, getHomeRoute } = useAuth();

  const [step, setStep] = useState("role");
  const [role, setRole] = useState(null);
  const [phone, setPhone] = useState("");
  const [otp, setOtp] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [devOtpHint, setDevOtpHint] = useState("");
  const [loading, setLoading] = useState(false);

  const roleConfig = ROLES.find((r) => r.id === role);
  const redirectAfterLogin = location.state?.from;

  if (isAuthenticated) {
    return <Navigate to={redirectAfterLogin || getHomeRoute()} replace />;
  }

  const goHome = (userRole) => {
    const home = redirectAfterLogin || getHomeRouteForRole(userRole);
    navigate(home, { replace: true });
  };

  const handleRoleSelect = (r) => {
    setRole(r.id);
    setStep(r.auth === "otp" ? "phone" : "credentials");
    if (r.id === "superadmin") setEmail("admin@sportscommunity.local");
    if (r.id === "communityadmin") setEmail("communityadmin@sportscommunity.local");
  };

  const handleSendOtp = async (e) => {
    e.preventDefault();
    if (phone.length < 10) return toast.error("Enter a valid 10-digit phone number");
    setLoading(true);
    try {
      const res = await sendOtp(phone);
      setStep("otp");
      if (res.devOtp) {
        setDevOtpHint(res.devOtp);
        toast.success(`OTP sent (dev: ${res.devOtp})`);
      } else {
        toast.success("OTP sent to your phone");
      }
    } catch (err) {
      toast.error(err.message || "Failed to send OTP");
    } finally {
      setLoading(false);
    }
  };

  const handleVerify = async () => {
    if (otp.length !== 6) return toast.error("Enter the 6-digit OTP");
    setLoading(true);
    try {
      const data = await verifyOtp(phone, otp);
      toast.success("Welcome back!");
      goHome(data.role);
    } catch (err) {
      toast.error(err.message || "Invalid OTP");
    } finally {
      setLoading(false);
    }
  };

  const handleEmailLogin = async (e) => {
    e.preventDefault();
    if (!email || !password) return toast.error("Enter email and password");
    setLoading(true);
    try {
      const data = await loginWithPassword(email, password);
      toast.success(`Welcome, ${data.fullName}!`);
      goHome(data.role);
    } catch (err) {
      toast.error(err.message || "Login failed");
    } finally {
      setLoading(false);
    }
  };

  const handleBack = () => {
    if (step === "otp") setStep("phone");
    else if (step === "phone" || step === "credentials") setStep("role");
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
              onClick={handleBack}
              className="mb-4 inline-flex items-center gap-1.5 text-sm text-muted-foreground hover:text-foreground"
            >
              <ArrowLeft className="h-4 w-4" /> Back
            </button>
          )}

          <div className="rounded-xl border border-border bg-card p-8 shadow-sm space-y-6">
            {step === "role" && (
              <>
                <div className="space-y-2">
                  <p className="text-label">Step 1</p>
                  <h1 className="font-display text-3xl font-semibold tracking-tight">Welcome back</h1>
                  <p className="text-sm text-muted-foreground">How will you be using PlayDistrict today?</p>
                </div>
                <div className="grid grid-cols-1 gap-3">
                  {ROLES.map((r) => (
                    <button
                      key={r.id}
                      data-testid={`role-${r.id === "communityadmin" ? "admin" : r.id === "superadmin" ? "superadmin" : "member"}-button`}
                      onClick={() => handleRoleSelect(r)}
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
                  <p className="text-label">Player login</p>
                  <h1 className="font-display text-3xl font-semibold tracking-tight">Enter your number</h1>
                  <p className="text-sm text-muted-foreground">We'll send you a 6-digit verification code.</p>
                </div>
                <div className="space-y-2">
                  <label className="text-xs font-medium text-muted-foreground" htmlFor="phone">Phone number</label>
                  <div className="flex items-center gap-2 rounded-md border border-border bg-card px-3 h-12 focus-within:ring-2 focus-within:ring-ring">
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
              </form>
            )}

            {step === "otp" && (
              <div className="space-y-6">
                <div className="space-y-2">
                  <p className="text-label">Verify</p>
                  <h1 className="font-display text-3xl font-semibold tracking-tight">Enter the code</h1>
                  <p className="text-sm text-muted-foreground">
                    Sent to <span className="font-mono text-foreground">+91 {phone}</span>
                    {devOtpHint && <span className="block mt-1 text-teal-500">Dev OTP: {devOtpHint}</span>}
                  </p>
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
              </div>
            )}

            {step === "credentials" && (
              <form onSubmit={handleEmailLogin} className="space-y-6">
                <div className="space-y-2">
                  <p className="text-label">{roleConfig?.title}</p>
                  <h1 className="font-display text-3xl font-semibold tracking-tight">Sign in with email</h1>
                  <p className="text-sm text-muted-foreground">
                    {role === "superadmin"
                      ? "Platform master access — manage all communities"
                      : "Community admin access — manage your games & bookings"}
                  </p>
                </div>
                <div className="space-y-4">
                  <div className="space-y-2">
                    <label className="text-xs font-medium text-muted-foreground">Email</label>
                    <div className="flex items-center gap-2 rounded-md border border-border px-3 h-12">
                      <Mail className="h-4 w-4 text-muted-foreground" />
                      <Input
                        data-testid="login-email-input"
                        type="email"
                        value={email}
                        onChange={(e) => setEmail(e.target.value)}
                        className="border-0 shadow-none focus-visible:ring-0 h-10 px-0"
                        placeholder="admin@example.com"
                      />
                    </div>
                  </div>
                  <div className="space-y-2">
                    <div className="flex items-center justify-between">
                      <label className="text-xs font-medium text-muted-foreground">Password</label>
                      {role === "communityadmin" && (
                        <Link
                          to="/forgot-password"
                          data-testid="login-forgot-password-link"
                          className="text-xs text-teal-500 hover:underline"
                        >
                          Forgot password?
                        </Link>
                      )}
                    </div>
                    <div className="flex items-center gap-2 rounded-md border border-border px-3 h-12">
                      <Lock className="h-4 w-4 text-muted-foreground" />
                      <Input
                        data-testid="login-password-input"
                        type="password"
                        value={password}
                        onChange={(e) => setPassword(e.target.value)}
                        className="border-0 shadow-none focus-visible:ring-0 h-10 px-0"
                        placeholder="••••••••"
                      />
                    </div>
                  </div>
                </div>
                <Button data-testid="login-submit-button" type="submit" disabled={loading} className="w-full h-12 bg-foreground text-background hover:bg-foreground/90">
                  {loading ? "Signing in..." : "Sign in"}
                </Button>
                {role === "superadmin" && (
                  <p className="text-xs text-muted-foreground text-center">
                    Dev: admin@sportscommunity.local / Admin@12345
                  </p>
                )}
                {role === "communityadmin" && (
                  <p className="text-xs text-muted-foreground text-center">
                    Dev: communityadmin@sportscommunity.local / Admin@12345
                  </p>
                )}
              </form>
            )}
          </div>
          <p className="text-xs text-muted-foreground text-center mt-6 inline-flex items-center justify-center gap-1.5 w-full">
            <ShieldCheck className="h-3 w-3" /> Secured with JWT authentication
          </p>
        </div>
      </main>
    </div>
  );
}
