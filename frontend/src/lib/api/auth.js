import { apiClient } from "./client";

const STORAGE_KEYS = {
  accessToken: "accessToken",
  refreshToken: "refreshToken",
  user: "authUser",
};

function persistAuth(data) {
  localStorage.setItem(STORAGE_KEYS.accessToken, data.accessToken);
  localStorage.setItem(STORAGE_KEYS.refreshToken, data.refreshToken);
  localStorage.setItem(
    STORAGE_KEYS.user,
    JSON.stringify({
      userId: data.userId,
      email: data.email,
      fullName: data.fullName,
      role: data.role,
    })
  );
}

export function getStoredUser() {
  try {
    const raw = localStorage.getItem(STORAGE_KEYS.user);
    return raw ? JSON.parse(raw) : null;
  } catch {
    return null;
  }
}

export function clearAuth() {
  localStorage.removeItem(STORAGE_KEYS.accessToken);
  localStorage.removeItem(STORAGE_KEYS.refreshToken);
  localStorage.removeItem(STORAGE_KEYS.user);
}

export const authApi = {
  login: async (email, password) => {
    const { data } = await apiClient.post("/auth/login", { email, password });
    persistAuth(data);
    return data;
  },

  sendOtp: async (phoneNumber) => {
    const { data } = await apiClient.post("/auth/send-otp", { phoneNumber });
    return data;
  },

  verifyOtp: async (phoneNumber, otp) => {
    const { data } = await apiClient.post("/auth/verify-otp", { phoneNumber, otp });
    persistAuth(data);
    return data;
  },

  logout: async () => {
    const refreshToken = localStorage.getItem(STORAGE_KEYS.refreshToken);
    try {
      if (refreshToken) await apiClient.post("/auth/logout", { refreshToken });
    } finally {
      clearAuth();
    }
  },

  sendForgotPasswordOtp: async (email) => {
    const { data } = await apiClient.post("/auth/forgot-password/send-otp", { email });
    return data;
  },

  verifyForgotPasswordOtp: async (email, emailOtp, phoneOtp) => {
    const { data } = await apiClient.post("/auth/forgot-password/verify-otp", {
      email,
      emailOtp,
      phoneOtp,
    });
    return data;
  },

  resetPassword: async (email, resetToken, newPassword) => {
    const { data } = await apiClient.post("/auth/forgot-password/reset", {
      email,
      resetToken,
      newPassword,
    });
    return data;
  },
};

export function getHomeRouteForRole(role) {
  if (role === "SuperAdmin") return "/platform";
  if (role === "CommunityAdmin") return "/admin";
  return "/dashboard";
}
