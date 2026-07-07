import axios from "axios";

const API_URL = process.env.REACT_APP_API_URL || "http://localhost:5193/api/v1";

export const apiClient = axios.create({
  baseURL: API_URL,
  headers: { "Content-Type": "application/json" },
});

apiClient.interceptors.request.use((config) => {
  const token = localStorage.getItem("accessToken");
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

apiClient.interceptors.response.use(
  (res) => res,
    (err) => {
    const data = err.response?.data;
    const message =
      data?.detail ||
      (data?.errors && Object.entries(data.errors).map(([k, v]) => `${k}: ${v.join(", ")}`).join("; ")) ||
      data?.title ||
      (data?.errors && Object.values(data.errors).flat().join(", ")) ||
      err.message;
    return Promise.reject(new Error(message));
  }
);
