
export interface AdminDashboard {
  totalUsers: number;
  totalPatients: number;
  totalDoctors: number;
  verifiedDoctors: number;
  pendingDoctors: number;
  totalAppointments: number;
  pendingAppointments: number;
  totalMedicalRecords: number;
}


export interface AuditLog {
  id: number;
  userId: number | null;
  action: string;
  entityName: string;
  entityId: string | null;
  details: string | null;
  ipAddress: string | null;
  timestamp: string;
}

export interface PagedAdminResponse<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}


export interface AdminDoctor {
  doctorId: number;
  userId: number;
  firstName: string;
  lastName: string;
  email: string;
  specialization: string;
  licenseNumber: string;
  applicationStatus: number;
  createdAt: string;
}


export interface AdminUser {
  userId: number;
  firstName: string;
  lastName: string;
  email: string;
  role: string;
  isActive: boolean;
  createdAt: string;
}

export interface UpdateUserStatusRequest {
  isActive: boolean;
}

export interface AdminPatient {
  patientId: number;
  userId: number;

  firstName: string;
  lastName: string;
  email: string;

  dateOfBirth: string | null;
  gender: string | null;
  bloodType: string | null;
  address: string | null;

  isActive: boolean;
  createdAt: string;
}

export interface AdminPermission {
  permissionId: number;

  doctorId: number;
  doctorName: string;
  doctorEmail: string;

  patientId: number;
  patientName: string;
  patientEmail: string;

  reason: string | null;
  status: string;

  createdAt: string;
  expiresAt: string | null;
  respondedAt: string | null;
}

export interface AdminAppointment {
  appointmentId: number;

  patientId: number;
  patientName: string;
  patientEmail: string;

  doctorId: number;
  doctorName: string;
  doctorEmail: string;

  startAt: string;
  endAt: string;

  reason: string | null;
  notes: string | null;

  status: string;
  createdAt: string;
}

export interface AdminMedicalRecord {
  recordId: number;

  patientId: number;
  patientName: string;
  patientEmail: string;

  doctorId: number;
  doctorName: string;
  doctorEmail: string;

  title: string;
  diagnosis: string;
  description: string | null;
  treatment: string | null;
  prescription: string | null;

  recordDate: string;
  createdAt: string;

  status: string;
  filesCount: number;
}
