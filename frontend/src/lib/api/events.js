import { apiClient } from "./client";

export const eventsApi = {
  getPublished: async (params = {}) => {
    const { data } = await apiClient.get("/events/published", { params });
    return data;
  },

  getBatchDetails: async (batchId) => {
    const { data } = await apiClient.get(`/events/batches/${batchId}`);
    return data;
  },
};
