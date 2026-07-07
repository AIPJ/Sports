import { apiClient } from "./client";

const API_BASE = process.env.REACT_APP_API_URL?.replace("/api/v1", "") || "http://localhost:5193";

export const adminCommunityApi = {
  getMyCommunity: () => apiClient.get("/admin/my-community").then((r) => r.data),

  updateProfile: (payload) =>
    apiClient.put("/admin/my-community/profile", payload).then((r) => r.data),

  uploadKyc: (documentType, file) => {
    const form = new FormData();
    form.append("documentType", documentType);
    form.append("file", file);
    return apiClient
      .post("/admin/my-community/upload-kyc", form, {
        headers: { "Content-Type": "multipart/form-data" },
      })
      .then((r) => r.data);
  },
};

export function kycImageUrl(path) {
  if (!path) return null;
  if (path.startsWith("http")) return path;
  return `${API_BASE}${path}`;
}
