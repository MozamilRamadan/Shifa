import api from "./api";
import type {
  AdminDashboard,
  AuditLog,
  AdminDoctor,
  AdminPatient,
  AdminMedicalRecord,
  AdminPermission,
  AdminUser,
  PagedAdminResponse,
} from "../types/admin";

import type {
  AdminAppointment,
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

  async getPatients(
    pageNumber = 1,
    pageSize = 10,
  ): Promise<PagedAdminResponse<AdminPatient>> {
    const response = await api.get<PagedAdminResponse<AdminPatient>>(
      `${ADMIN_ENDPOINT}/patients`,
      { params: { pageNumber, pageSize } },
    );

    return response.data;
  },

  async getMedicalRecords(
  pageNumber: number = 1,
  pageSize: number = 10,
): Promise<PagedAdminResponse<AdminMedicalRecord>> {
  const response = await api.get<PagedAdminResponse<AdminMedicalRecord>>(
    `${ADMIN_ENDPOINT}/medical-records`,
    {
      params: {
        pageNumber,
        pageSize,
      },
    },
  );

  return response.data;
},

  async getPermissions(
  pageNumber = 1,
  pageSize = 10,
  ): Promise<PagedAdminResponse<AdminPermission>> {
    const response = await api.get<PagedAdminResponse<AdminPermission>>(
      `${ADMIN_ENDPOINT}/permissions`,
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

  async getUsers(
    pageNumber = 1,
    pageSize = 10,
  ): Promise<PagedAdminResponse<AdminUser>> {
    const response = await api.get<PagedAdminResponse<AdminUser>>(
      `${ADMIN_ENDPOINT}/users`,
      { params: { pageNumber, pageSize } },
    );

    return response.data;
  },

  async updateUserStatus(
    userId: number,
    isActive: boolean,
  ): Promise<void> {
    await api.put(
      `${ADMIN_ENDPOINT}/users/${userId}/status`,
      { isActive },
    );
  },

  async getAppointments(
  pageNumber: number = 1,
  pageSize: number = 10,
  ): Promise<PagedAdminResponse<AdminAppointment>> {
    const response = await api.get<PagedAdminResponse<AdminAppointment>>(
      `${ADMIN_ENDPOINT}/appointments`,
      {
        params: { pageNumber, pageSize },
      },
    );

    return response.data;
  },

};
