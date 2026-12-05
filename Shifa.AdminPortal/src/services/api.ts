
import axios from "axios";

const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
  headers: {
    "Content-Type": "application/json",
  },
  timeout: 15000,
});

api.interceptors.request.use((config) => {
  const storedAuth = sessionStorage.getItem("shifa.auth");

  if (storedAuth) {
    try {
      const auth = JSON.parse(storedAuth) as {
        accessToken?: string;
      };

      if (auth.accessToken) {
        config.headers.Authorization = `Bearer ${auth.accessToken}`;
      }
    } catch {
      sessionStorage.removeItem("shifa.auth");
    }
  }

  return config;
});

export default api;
