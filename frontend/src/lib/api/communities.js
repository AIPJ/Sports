import { apiClient } from "./client";

export const communitiesApi = {
  list: (params = {}) =>
    apiClient.get("/communities", { params: { pageSize: 100, ...params } }).then((r) => r.data),

  getById: (id) => apiClient.get(`/communities/${id}`).then((r) => r.data),

  getPlatformDetail: (id) => apiClient.get(`/communities/${id}/platform-detail`).then((r) => r.data),

  assignAdmin: (id, payload) =>
    apiClient.post(`/communities/${id}/assign-admin`, payload).then((r) => r.data),

  getMembers: (id, params = {}) =>
    apiClient.get(`/communities/${id}/members`, { params }).then((r) => r.data),

  create: (payload) => apiClient.post("/communities", payload).then((r) => r.data),

  update: (id, payload) => apiClient.put(`/communities/${id}`, payload).then((r) => r.data),

  delete: (id) => apiClient.delete(`/communities/${id}`),
};
