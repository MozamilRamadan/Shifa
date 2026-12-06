
using Shifa.Application.DTOs.Admin;
using Shifa.Domain.Entities.Administration;

namespace Shifa.Application.Interfaces.Admin;

public interface IAdminService
{
    Task<AdminDashboardResponse> GetDashboardAsync();

    Task<PagedAdminResponse<AdminUserResponse>> GetUsersAsync(
        int pageNumber,
        int pageSize);

    Task<PagedAdminResponse<AdminDoctorResponse>> GetDoctorsAsync(
        int pageNumber,
        int pageSize);

    Task<PagedAdminResponse<AdminPatientResponse>> GetPatientsAsync(
        int pageNumber,
        int pageSize);

    Task UpdateUserStatusAsync(
        int userId,
        UpdateUserStatusRequest request,
        int adminUserId,
        string? ipAddress);

    Task UpdateDoctorApplicationStatusAsync(
        int doctorId,
        UpdateDoctorVerificationRequest request,
        int adminUserId,
        string? ipAddress);

    Task<PagedAdminResponse<AuditLogResponse>> GetAuditLogsAsync(
        int pageNumber,
        int pageSize,
        string? action,
        string? entityName,
        int? userId);

    Task<PagedAdminResponse<AdminPermissionResponse>> GetPermissionsAsync(
    int pageNumber,
    int pageSize);

    Task<PagedAdminResponse<AdminAppointmentResponse>> GetAppointmentsAsync(
    int pageNumber,
    int pageSize);

    Task<PagedAdminResponse<AdminMedicalRecordResponse>> GetMedicalRecordsAsync(
    int pageNumber,
    int pageSize);

}
