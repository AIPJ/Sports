import { apiClient } from "./client";

export const paymentsApi = {
  createOrder: async (bookingId) => {
    const { data } = await apiClient.post("/payments/create-order", { bookingId });
    return data;
  },

  confirmCashfree: async (orderId) => {
    const { data } = await apiClient.post("/payments/confirm-cashfree", { orderId });
    return data;
  },
};
