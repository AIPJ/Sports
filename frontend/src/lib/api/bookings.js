import { apiClient } from "./client";

export const bookingsApi = {
  createForBatch: async (batchId) => {
    const { data } = await apiClient.post(`/bookings/batch/${batchId}`);
    return data;
  },

  createForGame: async (gameId) => {
    const { data } = await apiClient.post("/bookings", { gameId });
    return data;
  },

  getMine: async (page = 1, pageSize = 20) => {
    const { data } = await apiClient.get("/bookings/my", { params: { pageNumber: page, pageSize } });
    return data;
  },
};
