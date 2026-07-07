import { apiClient } from "./client";

export const adminEventsApi = {
  list: (params = {}) => apiClient.get("/admin/events", { params }).then((r) => r.data),
  create: (payload) => apiClient.post("/admin/events", payload).then((r) => r.data),
  getById: (id) => apiClient.get(`/admin/events/${id}`).then((r) => r.data),
  getFullDetails: (id) => apiClient.get(`/admin/events/${id}/full-details`).then((r) => r.data),
  update: (id, payload) => apiClient.put(`/admin/events/${id}`, payload).then((r) => r.data),
  publish: (id) => apiClient.post(`/admin/events/${id}/publish`).then((r) => r.data),
  cancel: (id) => apiClient.post(`/admin/events/${id}/cancel`).then((r) => r.data),
  duplicate: (id) => apiClient.post(`/admin/events/${id}/duplicate`).then((r) => r.data),
  createTimeSlot: (eventId, payload) =>
    apiClient.post(`/admin/events/${eventId}/timeslots`, payload).then((r) => r.data),
  updateTimeSlot: (id, payload) =>
    apiClient.put(`/admin/timeslots/${id}`, payload).then((r) => r.data),
  deleteTimeSlot: (id) => apiClient.delete(`/admin/timeslots/${id}`).then((r) => r.data),
  createBatch: (timeSlotId, payload) =>
    apiClient.post(`/admin/timeslots/${timeSlotId}/batches`, payload).then((r) => r.data),
  updateBatch: (id, payload) => apiClient.put(`/admin/batches/${id}`, payload).then((r) => r.data),
  deleteBatch: (id) => apiClient.delete(`/admin/batches/${id}`).then((r) => r.data),
};

/** Format Date to API date-only string */
export function toDateOnly(date) {
  if (!date) return null;
  const y = date.getFullYear();
  const m = String(date.getMonth() + 1).padStart(2, "0");
  const d = String(date.getDate()).padStart(2, "0");
  return `${y}-${m}-${d}`;
}

/** HH:mm from time input -> HH:mm:ss for API */
export function toTimeOnly(timeStr) {
  if (!timeStr) return "00:00:00";
  return timeStr.length === 5 ? `${timeStr}:00` : timeStr;
}

export function formatTime12(timeStr) {
  if (!timeStr) return "";
  const [h, m] = timeStr.split(":");
  const hour = parseInt(h, 10);
  const ampm = hour >= 12 ? "PM" : "AM";
  const h12 = hour % 12 || 12;
  return `${h12}:${m} ${ampm}`;
}

export function extractEventId(result) {
  return result?.session?.id || result?.Session?.id || result?.id || null;
}
