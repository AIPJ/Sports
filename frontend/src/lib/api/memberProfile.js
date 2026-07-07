import { apiClient } from "./client";

export const memberProfileApi = {
  getMyProfile: async () => {
    const { data } = await apiClient.get("/members/me/profile");
    return data;
  },

  updateProfile: async (payload) => {
    const { data } = await apiClient.put("/members/me/profile", payload);
    return data;
  },
};
