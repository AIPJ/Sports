import { createContext, useCallback, useContext, useMemo, useState } from "react";
import { authApi, clearAuth, getHomeRouteForRole, getStoredUser } from "@/lib/api/auth";

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => getStoredUser());

  const applyAuth = useCallback((data) => {
    const next = {
      userId: data.userId,
      email: data.email,
      fullName: data.fullName,
      role: data.role,
    };
    setUser(next);
    return next;
  }, []);

  const loginWithPassword = useCallback(async (email, password) => {
    const data = await authApi.login(email, password);
    return applyAuth(data);
  }, [applyAuth]);

  const sendOtp = useCallback((phoneNumber) => authApi.sendOtp(phoneNumber), []);

  const verifyOtp = useCallback(async (phoneNumber, otp) => {
    const data = await authApi.verifyOtp(phoneNumber, otp);
    return applyAuth(data);
  }, [applyAuth]);

  const logout = useCallback(async () => {
    await authApi.logout();
    setUser(null);
  }, []);

  const value = useMemo(
    () => ({
      user,
      isAuthenticated: !!user && !!localStorage.getItem("accessToken"),
      isSuperAdmin: user?.role === "SuperAdmin",
      isCommunityAdmin: user?.role === "CommunityAdmin",
      isMember: user?.role === "Member",
      loginWithPassword,
      sendOtp,
      verifyOtp,
      logout,
      getHomeRoute: () => (user ? getHomeRouteForRole(user.role) : "/login"),
    }),
    [user, loginWithPassword, sendOtp, verifyOtp, logout]
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const ctx = useContext(AuthContext);
  if (!ctx) throw new Error("useAuth must be used within AuthProvider");
  return ctx;
}
