import { apiClient } from "./client";

export const waitlistApi = {
  joinGame: (gameId) => apiClient.post("/waitlist", { gameId }).then((r) => r.data),
  joinBatch: (batchId) => apiClient.post(`/waitlist/batch/${batchId}`).then((r) => r.data),
};
