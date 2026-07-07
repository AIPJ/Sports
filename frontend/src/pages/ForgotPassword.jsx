import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { authApi } from "@/lib/api/auth";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Logo } from "@/components/Logo";
import { ThemeToggle } from "@/components/ThemeToggle";
import { InputOTP, InputOTPGroup, InputOTPSlot, InputOTPSeparator } from "@/components/ui/input-otp";
import { ArrowLeft, Mail, Lock, Phone, ShieldCheck } from "lucide-react";
import { toast } from "sonner";

export default function ForgotPassword() {
  const navigate = useNavigate();
  const [step, setStep] = useState("email");
  const [email, setEmail] = useState("");
  const [maskedPhone, setMaskedPhone] = useState("");
  const [emailOtp, setEmailOtp] = useState("");
  const [phoneOtp, setPhoneOtp] = useState("");
  const [resetToken, setResetToken] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [devHints, setDevHints] = useState({ email: "", phone: "" });
  const [loading, setLoading] = useState(false);

  const handleSendOtp = async (e) => {
    e.preventDefault();
    if (!email.trim()) return toast.error("Enter your registered email");
    setLoading(true);
    try {
      const res = await authApi.sendForgotPasswordOtp(email.trim());
      setMaskedPhone(res.maskedPhone);
      if (res.devEmailOtp || res.devPhoneOtp) {
        setDevHints({ email: res.devEmailOtp || "", phone: res.devPhoneOtp || "" });
        toast.success("Verification codes sent (see dev hints below)");
      } else {
        toast.success("Verification codes sent to your email and mobile");
      }
      setStep("verify");
    } catch (err) {
      toast.error(err.message || "Failed to send verification codes");
    } finally {
      setLoading(false);
    }
  };

  const handleVerifyOtp = async (e) => {
    e.preventDefault();
    if (emailOtp.length !== 6 || phoneOtp.length !== 6) {
      return toast.error("Enter both 6-digit codes");
    }
    setLoading(true);
    try {
      const res = await authApi.verifyForgotPasswordOtp(email.trim(), emailOtp, phoneOtp);
      setResetToken(res.resetToken);
      toast.success("Verified! Set your new password.");
      setStep("reset");
    } catch (err) {
      toast.error(err.message || "Invalid or expired codes");
    } finally {
      setLoading(false);
    }
  };

  const handleReset = async (e) => {
    e.preventDefault();
    if (password.length < 8) return toast.error("Password must be at least 8 characters");
    if (password !== confirmPassword) return toast.error("Passwords do not match");
    setLoading(true);
    try {
      await authApi.resetPassword(email.trim(), resetToken, password);
      toast.success("Password updated. Please sign in.");
      navigate("/login", { replace: true, state: { forgotPasswordSuccess: true } });
    } catch (err) {
      toast.error(err.message || "Failed to reset password");
    } finally {
      setLoading(false);
    }
  };

  const handleBack = () => {
    if (step === "verify") setStep("email");
    else if (step === "reset") setStep("verify");
    else navigate("/login");
  };

  return (
    <div className="min-h-screen flex flex-col" data-testid="forgot-password-page">
      <header className="px-4 sm:px-6 lg:px-8 h-16 flex items-center justify-between border-b border-border">
        <Logo />
        <ThemeToggle />
      </header>
      <main className="flex-1 flex items-center justify-center px-4 py-10 pd-gradient relative">
        <div className="absolute inset-0 grid-pattern opacity-40" />
        <div className="relative w-full max-w-md">
          <button
            data-testid="forgot-password-back-button"
            onClick={handleBack}
            className="mb-4 inline-flex items-center gap-1.5 text-sm text-muted-foreground hover:text-foreground"
          >
            <ArrowLeft className="h-4 w-4" /> Back
          </button>

          <div className="rounded-xl border border-border bg-card p-8 shadow-sm space-y-6">
            {step === "email" && (
              <form onSubmit={handleSendOtp} className="space-y-6">
                <div className="space-y-2">
                  <p className="text-label">Community Admin</p>
                  <h1 className="font-display text-3xl font-semibold tracking-tight">Forgot password</h1>
                  <p className="text-sm text-muted-foreground">
                    Enter your registered email. We will send verification codes to your email and mobile number.
                  </p>
                </div>
                <div className="space-y-2">
                  <label className="text-xs font-medium text-muted-foreground">Email</label>
                  <div className="flex items-center gap-2 rounded-md border border-border px-3 h-12">
                    <Mail className="h-4 w-4 text-muted-foreground" />
                    <Input
                      data-testid="forgot-password-email-input"
                      type="email"
                      value={email}
                      onChange={(e) => setEmail(e.target.value)}
                      className="border-0 shadow-none focus-visible:ring-0 h-10 px-0"
                      placeholder="admin@yourclub.com"
                    />
                  </div>
                </div>
                <Button
                  data-testid="forgot-password-send-otp-button"
                  type="submit"
                  disabled={loading}
                  className="w-full h-12 bg-foreground text-background hover:bg-foreground/90"
                >
                  {loading ? "Sending..." : "Send verification codes"}
                </Button>
              </form>
            )}

            {step === "verify" && (
              <form onSubmit={handleVerifyOtp} className="space-y-6">
                <div className="space-y-2">
                  <p className="text-label">Verify identity</p>
                  <h1 className="font-display text-3xl font-semibold tracking-tight">Enter both codes</h1>
                  <p className="text-sm text-muted-foreground">
                    Email code sent to <span className="font-mono text-foreground">{email}</span>
                    <br />
                    Mobile code sent to <span className="font-mono text-foreground">+91 {maskedPhone}</span>
                  </p>
                  {(devHints.email || devHints.phone) && (
                    <p className="text-xs text-teal-500">
                      Dev — Email OTP: {devHints.email} · Phone OTP: {devHints.phone}
                    </p>
                  )}
                </div>

                <div className="space-y-4">
                  <div className="space-y-2">
                    <label className="text-xs font-medium text-muted-foreground flex items-center gap-1.5">
                      <Mail className="h-3.5 w-3.5" /> Email verification code
                    </label>
                    <div className="flex justify-center" data-testid="forgot-password-email-otp-input">
                      <InputOTP maxLength={6} value={emailOtp} onChange={setEmailOtp}>
                        <InputOTPGroup>
                          <InputOTPSlot index={0} /><InputOTPSlot index={1} /><InputOTPSlot index={2} />
                        </InputOTPGroup>
                        <InputOTPSeparator />
                        <InputOTPGroup>
                          <InputOTPSlot index={3} /><InputOTPSlot index={4} /><InputOTPSlot index={5} />
                        </InputOTPGroup>
                      </InputOTP>
                    </div>
                  </div>
                  <div className="space-y-2">
                    <label className="text-xs font-medium text-muted-foreground flex items-center gap-1.5">
                      <Phone className="h-3.5 w-3.5" /> Mobile verification code
                    </label>
                    <div className="flex justify-center" data-testid="forgot-password-phone-otp-input">
                      <InputOTP maxLength={6} value={phoneOtp} onChange={setPhoneOtp}>
                        <InputOTPGroup>
                          <InputOTPSlot index={0} /><InputOTPSlot index={1} /><InputOTPSlot index={2} />
                        </InputOTPGroup>
                        <InputOTPSeparator />
                        <InputOTPGroup>
                          <InputOTPSlot index={3} /><InputOTPSlot index={4} /><InputOTPSlot index={5} />
                        </InputOTPGroup>
                      </InputOTP>
                    </div>
                  </div>
                </div>

                <Button
                  data-testid="forgot-password-verify-button"
                  type="submit"
                  disabled={loading || emailOtp.length !== 6 || phoneOtp.length !== 6}
                  className="w-full h-12 bg-foreground text-background hover:bg-foreground/90"
                >
                  {loading ? "Verifying..." : "Verify & continue"}
                </Button>
              </form>
            )}

            {step === "reset" && (
              <form onSubmit={handleReset} className="space-y-6">
                <div className="space-y-2">
                  <p className="text-label">New password</p>
                  <h1 className="font-display text-3xl font-semibold tracking-tight">Set a new password</h1>
                  <p className="text-sm text-muted-foreground">Minimum 8 characters.</p>
                </div>
                <div className="space-y-4">
                  <div className="space-y-2">
                    <label className="text-xs font-medium text-muted-foreground">New password</label>
                    <div className="flex items-center gap-2 rounded-md border border-border px-3 h-12">
                      <Lock className="h-4 w-4 text-muted-foreground" />
                      <Input
                        data-testid="forgot-password-new-password-input"
                        type="password"
                        value={password}
                        onChange={(e) => setPassword(e.target.value)}
                        className="border-0 shadow-none focus-visible:ring-0 h-10 px-0"
                        placeholder="••••••••"
                      />
                    </div>
                  </div>
                  <div className="space-y-2">
                    <label className="text-xs font-medium text-muted-foreground">Confirm password</label>
                    <div className="flex items-center gap-2 rounded-md border border-border px-3 h-12">
                      <Lock className="h-4 w-4 text-muted-foreground" />
                      <Input
                        data-testid="forgot-password-confirm-password-input"
                        type="password"
                        value={confirmPassword}
                        onChange={(e) => setConfirmPassword(e.target.value)}
                        className="border-0 shadow-none focus-visible:ring-0 h-10 px-0"
                        placeholder="••••••••"
                      />
                    </div>
                  </div>
                </div>
                <Button
                  data-testid="forgot-password-reset-button"
                  type="submit"
                  disabled={loading}
                  className="w-full h-12 bg-foreground text-background hover:bg-foreground/90"
                >
                  {loading ? "Updating..." : "Update password"}
                </Button>
              </form>
            )}
          </div>

          <p className="text-xs text-muted-foreground text-center mt-6">
            Remember your password?{" "}
            <Link to="/login" className="text-teal-500 hover:underline">
              Back to sign in
            </Link>
          </p>
          <p className="text-xs text-muted-foreground text-center mt-2 inline-flex items-center justify-center gap-1.5 w-full">
            <ShieldCheck className="h-3 w-3" /> Dual verification required for community admins
          </p>
        </div>
      </main>
    </div>
  );
}
