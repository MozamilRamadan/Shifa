using Shifa.Application.DTOs.Admin;
using Shifa.Application.Exceptions;
using Shifa.Application.Interfaces.Admin;
using Shifa.Domain.Entities.Administration;
using Shifa.Domain.Enums;

namespace Shifa.Application.Services.Admin;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _adminRepository;
    private readonly IAuditLogService _auditLogService;

    public AdminService(
        IAdminRepository adminRepository,
        IAuditLogService auditLogService)
    {
        _adminRepository = adminRepository;
        _auditLogService = auditLogService;
    }

    public Task<AdminDashboardResponse> GetDashboardAsync()
    {
        return _adminRepository.GetDashboardAsync();
    }

    public async Task<PagedAdminResponse<AdminUserResponse>> GetUsersAsync(
        int pageNumber,
        int pageSize)
    {
        ValidatePagination(pageNumber, pageSize);

        return await _adminRepository.GetUsersAsync(pageNumber, pageSize);
    }

    public async Task<PagedAdminResponse<AdminDoctorResponse>> GetDoctorsAsync(
        int pageNumber,
        int pageSize)
    {
        ValidatePagination(pageNumber, pageSize);

        return await _adminRepository.GetDoctorsAsync(pageNumber, pageSize);
    }

    public async Task<PagedAdminResponse<AdminPatientResponse>> GetPatientsAsync(
        int pageNumber,
        int pageSize)
    {
        ValidatePagination(pageNumber, pageSize);

        return await _adminRepository.GetPatientsAsync(pageNumber, pageSize);
    }

    public async Task<PagedAdminResponse<AdminPermissionResponse>> GetPermissionsAsync(
    int pageNumber,
    int pageSize)
    {
        ValidatePagination(pageNumber, pageSize);

        return await _adminRepository.GetPermissionsAsync(
            pageNumber,
            pageSize);
    }

    public async Task<PagedAdminResponse<AuditLogResponse>> GetAuditLogsAsync(
        int pageNumber,
        int pageSize,
        string? action,
        string? entityName,
        int? userId)
    {
        ValidatePagination(pageNumber, pageSize);

        if (userId.HasValue && userId.Value <= 0)
            throw new ArgumentException("Invalid user ID.");

        var (items, totalCount) = await _auditLogService.GetPagedAsync(
            pageNumber,
            pageSize,
            action,
            entityName,
            userId);

        var responseItems = items.Select(a => new AuditLogResponse
        {
            Id = a.Id,
            UserId = a.UserId,
            Action = a.Action,
            EntityName = a.EntityName,
            EntityId = a.EntityId,
            Details = a.Details,
            IpAddress = a.IpAddress,
            Timestamp = a.Timestamp
        }).ToList();

        return new PagedAdminResponse<AuditLogResponse>
        {
            Items = responseItems,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task UpdateUserStatusAsync(
        int userId,
        UpdateUserStatusRequest request,
        int adminUserId,
        string? ipAddress)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid user ID.");

        if (adminUserId <= 0)
            throw new ArgumentException("Invalid admin user ID.");

        ArgumentNullException.ThrowIfNull(request);

        var updated = await _adminRepository.UpdateUserStatusAsync(
            userId, request.IsActive);

        if (!updated)
            throw new NotFoundException("User not found.");

        await _auditLogService.LogAsync(new AuditLog
        {
            UserId = adminUserId,
            Action = "UserStatusUpdated",
            EntityName = "User",
            EntityId = userId.ToString(),
            Details = $"IsActive changed to {request.IsActive}.",
            IpAddress = ipAddress,
            Timestamp = DateTime.UtcNow
        });
    }

    public async Task UpdateDoctorApplicationStatusAsync(
        int doctorId,
        UpdateDoctorVerificationRequest request,
        int adminUserId,
        string? ipAddress)
    {
        if (doctorId <= 0)
            throw new ArgumentException("Invalid doctor ID.");

        if (adminUserId <= 0)
            throw new ArgumentException("Invalid admin user ID.");

        ArgumentNullException.ThrowIfNull(request);

        if (request.ApplicationStatus == DoctorApplicationStatus.Pending)
            throw new ArgumentException("Invalid application status.");

        if (!Enum.IsDefined(request.ApplicationStatus))
            throw new ArgumentException("Invalid application status.");

        var updated = await _adminRepository.UpdateDoctorApplicationStatusAsync(
            doctorId,
            request.ApplicationStatus);

        if (!updated)
            throw new NotFoundException("Doctor not found.");

        await _auditLogService.LogAsync(new AuditLog
        {
            UserId = adminUserId,
            Action = "DoctorApplicationStatusUpdated",
            EntityName = "Doctor",
            EntityId = doctorId.ToString(),
            Details = $"ApplicationStatus changed to {request.ApplicationStatus}.",
            IpAddress = ipAddress,
            Timestamp = DateTime.UtcNow
        });
    }

    private static void ValidatePagination(int pageNumber, int pageSize)
    {
        if (pageNumber < 1)
            throw new ArgumentException("Page number must be greater than zero.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentException("Page size must be between 1 and 100.");
    }


    public async Task<PagedAdminResponse<AdminAppointmentResponse>> GetAppointmentsAsync(
    int pageNumber,
    int pageSize)
    {
        ValidatePagination(pageNumber, pageSize);

        return await _adminRepository.GetAppointmentsAsync(
            pageNumber,
            pageSize);
    }

    public async Task<PagedAdminResponse<AdminMedicalRecordResponse>> GetMedicalRecordsAsync(
    int pageNumber,
    int pageSize)
    {
        ValidatePagination(pageNumber, pageSize);

        return await _adminRepository.GetMedicalRecordsAsync(
            pageNumber,
            pageSize);
    }


}