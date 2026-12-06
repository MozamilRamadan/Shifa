
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Shifa.Application.DTOs.Admin;
using Shifa.Application.Exceptions;
using Shifa.Application.Interfaces.Admin;
using Shifa.Domain.Enums;
using Shifa.Infrastructure.Identity;
using Shifa.Infrastructure.Persistence;

namespace Shifa.Infrastructure.Repositories.Admin;

public class AdminRepository : IAdminRepository
{
    private readonly ShifaDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminRepository(
        ShifaDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<AdminDashboardResponse> GetDashboardAsync()
    {
        return new AdminDashboardResponse
        {
            TotalUsers = await _context.Users.CountAsync(),
            TotalPatients = await _context.Patients.CountAsync(),
            TotalDoctors = await _context.Doctors.CountAsync(),

            VerifiedDoctors = await _context.Doctors.CountAsync(
                d => d.ApplicationStatus == DoctorApplicationStatus.Approved),

            PendingDoctors = await _context.Doctors.CountAsync(
                d => d.ApplicationStatus == DoctorApplicationStatus.Pending),

            TotalAppointments = await _context.Appointments.CountAsync(),

            PendingAppointments = await _context.Appointments.CountAsync(
                a => a.Status == AppointmentStatus.Pending),

            TotalMedicalRecords = await _context.MedicalRecords.CountAsync()
        };
    }

    public async Task<PagedAdminResponse<AdminUserResponse>> GetUsersAsync(
        int pageNumber,
        int pageSize)
    {
        var query = _context.Users
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAt);

        var totalCount = await query.CountAsync();

        var users = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var userIds = users.Select(u => u.Id).ToList();

        var userRoles = await (
            from userRole in _context.UserRoles
            join role in _context.Roles
                on userRole.RoleId equals role.Id
            where userIds.Contains(userRole.UserId)
            select new
            {
                userRole.UserId,
                RoleName = role.Name
            }
        ).ToListAsync();

        var rolesLookup = userRoles
            .GroupBy(x => x.UserId)
            .ToDictionary(
                group => group.Key,
                group => string.Join(", ",
                    group.Select(x => x.RoleName)));

        var items = users.Select(user => new AdminUserResponse
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email ?? string.Empty,
            Role = rolesLookup.GetValueOrDefault(user.Id, string.Empty),
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        }).ToList();

        return new PagedAdminResponse<AdminUserResponse>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<PagedAdminResponse<AdminDoctorResponse>> GetDoctorsAsync(
        int pageNumber,
        int pageSize)
    {
        var query =
            from doctor in _context.Doctors.AsNoTracking()
            join user in _context.Users.AsNoTracking()
                on doctor.UserId equals user.Id
            orderby doctor.CreatedAt descending
            select new AdminDoctorResponse
            {
                DoctorId = doctor.Id,
                UserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                Specialization = doctor.Specialization,
                LicenseNumber = doctor.LicenseNumber,
                ApplicationStatus = doctor.ApplicationStatus,
                CreatedAt = doctor.CreatedAt
            };

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedAdminResponse<AdminDoctorResponse>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<bool> UpdateUserStatusAsync(
        int userId,
        bool isActive)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            return false;

        user.IsActive = isActive;
        user.UpdatedAt = DateTime.UtcNow;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        return true;
    }

    public async Task<bool> UpdateDoctorApplicationStatusAsync(
        int doctorId,
        DoctorApplicationStatus applicationStatus)
    {
        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.Id == doctorId);

        if (doctor is null)
            return false;

        if (doctor.ApplicationStatus == applicationStatus)
            return true;

        if (doctor.ApplicationStatus != DoctorApplicationStatus.Pending)
            throw new ConflictException(
                "Only pending applications can be reviewed.");

        var user = await _userManager.FindByIdAsync(
            doctor.UserId.ToString());

        if (user is null)
            throw new InvalidOperationException("Doctor user not found.");

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            if (applicationStatus == DoctorApplicationStatus.Approved &&
                !await _userManager.IsInRoleAsync(user, "Doctor"))
            {
                var result = await _userManager.AddToRoleAsync(user, "Doctor");

                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        string.Join("; ", result.Errors.Select(e => e.Description)));
            }

            doctor.ApplicationStatus = applicationStatus;
            doctor.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        return true;
    }
    public async Task<PagedAdminResponse<AdminPatientResponse>> GetPatientsAsync(
    int pageNumber,
    int pageSize)
    {
        var query =
            from patient in _context.Patients.AsNoTracking()
            join user in _context.Users.AsNoTracking()
                on patient.UserId equals user.Id
            orderby user.CreatedAt descending
            select new AdminPatientResponse
            {
                PatientId = patient.Id,
                UserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                BloodType = patient.BloodType,
                Address = patient.Address,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedAdminResponse<AdminPatientResponse>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<PagedAdminResponse<AdminAppointmentResponse>> GetAppointmentsAsync(
    int pageNumber,
    int pageSize)
    {
        var query =
            from appointment in _context.Appointments.AsNoTracking()
            join patient in _context.Patients.AsNoTracking()
                on appointment.PatientId equals patient.Id
            join patientUser in _context.Users.AsNoTracking()
                on patient.UserId equals patientUser.Id
            join doctor in _context.Doctors.AsNoTracking()
                on appointment.DoctorId equals doctor.Id
            join doctorUser in _context.Users.AsNoTracking()
                on doctor.UserId equals doctorUser.Id
            orderby appointment.StartAt descending
            select new AdminAppointmentResponse
            {
                AppointmentId = appointment.Id,

                PatientId = patient.Id,
                PatientName = patientUser.FirstName + " " + patientUser.LastName,
                PatientEmail = patientUser.Email ?? string.Empty,

                DoctorId = doctor.Id,
                DoctorName = doctorUser.FirstName + " " + doctorUser.LastName,
                DoctorEmail = doctorUser.Email ?? string.Empty,

                StartAt = appointment.StartAt,
                EndAt = appointment.EndAt,

                Reason = appointment.Reason,
                Notes = appointment.Notes,

                Status = appointment.Status.ToString(),

                CreatedAt = appointment.CreatedAt
            };

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedAdminResponse<AdminAppointmentResponse>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
    
    public async Task<PagedAdminResponse<AdminPermissionResponse>> GetPermissionsAsync(
    int pageNumber,
    int pageSize)
    {
        var query =
            from permission in _context.PermissionRequests.AsNoTracking()
            join doctor in _context.Doctors.AsNoTracking()
                on permission.DoctorId equals doctor.Id
            join doctorUser in _context.Users.AsNoTracking()
                on doctor.UserId equals doctorUser.Id
            join patient in _context.Patients.AsNoTracking()
                on permission.PatientId equals patient.Id
            join patientUser in _context.Users.AsNoTracking()
                on patient.UserId equals patientUser.Id
            orderby permission.CreatedAt descending
            select new AdminPermissionResponse
            {
                PermissionId = permission.Id,

                DoctorId = doctor.Id,
                DoctorName = doctorUser.FirstName + " " + doctorUser.LastName,
                DoctorEmail = doctorUser.Email ?? string.Empty,

                PatientId = patient.Id,
                PatientName = patientUser.FirstName + " " + patientUser.LastName,
                PatientEmail = patientUser.Email ?? string.Empty,

                Reason = permission.Reason,
                Status = permission.Status.ToString(),

                CreatedAt = permission.CreatedAt,
                ExpiresAt = permission.ExpiresAt,
                RespondedAt = permission.RespondedAt
            };

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedAdminResponse<AdminPermissionResponse>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<PagedAdminResponse<AdminMedicalRecordResponse>> GetMedicalRecordsAsync(
    int pageNumber,
    int pageSize)
    {
        var query =
            from record in _context.MedicalRecords.AsNoTracking()
            join patient in _context.Patients.AsNoTracking()
                on record.PatientId equals patient.Id
            join patientUser in _context.Users.AsNoTracking()
                on patient.UserId equals patientUser.Id
            join doctor in _context.Doctors.AsNoTracking()
                on record.DoctorId equals doctor.Id
            join doctorUser in _context.Users.AsNoTracking()
                on doctor.UserId equals doctorUser.Id
            orderby record.RecordDate descending
            select new AdminMedicalRecordResponse
            {
                RecordId = record.Id,

                PatientId = patient.Id,
                PatientName = patientUser.FirstName + " " + patientUser.LastName,
                PatientEmail = patientUser.Email ?? string.Empty,

                DoctorId = doctor.Id,
                DoctorName = doctorUser.FirstName + " " + doctorUser.LastName,
                DoctorEmail = doctorUser.Email ?? string.Empty,

                Title = record.Title,
                Diagnosis = record.Diagnosis,
                Description = record.Description,
                Treatment = record.Treatment,
                Prescription = record.Prescription,

                RecordDate = record.RecordDate,
                CreatedAt = record.CreatedAt,

                Status = record.Status.ToString(),
                FilesCount = record.Files.Count()
            };

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedAdminResponse<AdminMedicalRecordResponse>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }


}
