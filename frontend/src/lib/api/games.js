import { apiClient } from "./client";

export const gamesApi = {
  list: (params = {}) =>
    apiClient.get("/games", { params: { pageSize: 100, ...params } }).then((r) => r.data),

  getById: (id) => apiClient.get(`/games/${id}`).then((r) => r.data),
};
