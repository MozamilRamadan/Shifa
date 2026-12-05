
import api from "./api";
import type {
  AdminDashboard,
  AuditLog,
  AdminDoctor,
  PagedAdminResponse,
} from "../types/admin";

const ADMIN_ENDPOINT = "/Admin";

export const adminService = {
  async getDashboard(): Promise<AdminDashboard> {
    const response = await api.get<AdminDashboard>(
      `${ADMIN_ENDPOINT}/dashboard`,
    );

    return response.data;
  },

  async getAuditLogs(
    pageNumber = 1,
    pageSize = 4,
  ): Promise<PagedAdminResponse<AuditLog>> {
    const response = await api.get<PagedAdminResponse<AuditLog>>(
      `${ADMIN_ENDPOINT}/audit-logs`,
      {
        params: { pageNumber, pageSize },
      },
    );

    return response.data;
  },
  async getDoctors(
  pageNumber = 1,
  pageSize = 10,
    ): Promise<PagedAdminResponse<AdminDoctor>> {
    const response = await api.get<PagedAdminResponse<AdminDoctor>>(
        `${ADMIN_ENDPOINT}/doctors`,
        { params: { pageNumber, pageSize } },
    );

    return response.data;
    },

    async updateDoctorApplicationStatus(
    doctorId: number,
    applicationStatus: 2 | 3,
    ): Promise<void> {
    await api.put(
        `${ADMIN_ENDPOINT}/doctors/${doctorId}/application-status`,
        { applicationStatus },
    );
    },
};
