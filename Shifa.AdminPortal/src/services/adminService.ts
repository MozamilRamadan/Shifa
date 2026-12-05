
import api from "./api";
import type { AdminDashboard } from "../types/admin";

const ADMIN_ENDPOINT = "/Admin";

export const adminService = {
  async getDashboard(): Promise<AdminDashboard> {
    const response = await api.get<AdminDashboard>(
      `${ADMIN_ENDPOINT}/dashboard`,
    );

    return response.data;
  },
};
