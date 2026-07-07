import { apiClient } from "./client";

export const adminBookingsApi = {
  list: (params = {}) =>
    apiClient.get("/admin/bookings", { params }).then((r) => r.data),
};
