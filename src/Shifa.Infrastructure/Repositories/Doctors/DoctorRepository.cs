using Microsoft.EntityFrameworkCore;
using Shifa.Application.DTOs.Doctors;
using Shifa.Application.Interfaces.Doctors;
using Shifa.Domain.Entities.Doctors;
using Shifa.Domain.Enums;
using Shifa.Infrastructure.Persistence;

namespace Shifa.Infrastructure.Repositories.Doctors;

public class DoctorRepository : IDoctorRepository
{
    private readonly ShifaDbContext _context;

    public DoctorRepository(ShifaDbContext context)
    {
        _context = context;
    }

    public async Task<DoctorProfileResponse?> GetByUserIdAsync(int userId)
    {
        return await _context.Doctors
            .AsNoTracking()
            .Where(d => d.UserId == userId)
            .Select(d => new DoctorProfileResponse
            {
                DoctorId = d.Id,
                UserId = d.UserId,
                Specialization = d.Specialization,
                LicenseNumber = d.LicenseNumber,
                Qualification = d.Qualification,
                YearsOfExperience = d.YearsOfExperience,
                ClinicAddress = d.ClinicAddress,
                ApplicationStatus = d.ApplicationStatus
            })
            .FirstOrDefaultAsync();
    }

    public async Task<DoctorProfileResponse?> CreateAsync(
        int userId,
        CreateDoctorProfileRequest request)
    {
        var doctor = new Doctor
        {
            UserId = userId,
            Specialization = request.Specialization,
            LicenseNumber = request.LicenseNumber,
            Qualification = request.Qualification,
            YearsOfExperience = request.YearsOfExperience,
            ClinicAddress = request.ClinicAddress,
            ApplicationStatus = DoctorApplicationStatus.Pending
        };

        await _context.Doctors.AddAsync(doctor);
        await _context.SaveChangesAsync();

        return await GetByUserIdAsync(userId);
    }

    public Task<bool> LicenseNumberExistsAsync(string licenseNumber)
    {
        return _context.Doctors
            .AnyAsync(d => d.LicenseNumber == licenseNumber);
    }


    public async Task<PagedDoctorsResponse> SearchAsync(
        string? searchTerm,
        string? specialization,
        int pageNumber,
        int pageSize)
    {
        var query =
            from doctor in _context.Doctors.AsNoTracking()
            join user in _context.Users.AsNoTracking()
                on doctor.UserId equals user.Id
            where doctor.ApplicationStatus == DoctorApplicationStatus.Approved
                  && user.IsActive
            select new { Doctor = doctor, User = user };

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var pattern = $"%{searchTerm.Trim()}%";

            query = query.Where(x =>
                EF.Functions.ILike(
                    x.User.FirstName + " " + x.User.LastName,
                    pattern)
                || EF.Functions.ILike(
                    x.Doctor.Specialization,
                    pattern));
        }

        if (!string.IsNullOrWhiteSpace(specialization))
        {
            var specializationPattern = specialization.Trim();

            query = query.Where(x =>
                EF.Functions.ILike(
                    x.Doctor.Specialization,
                    specializationPattern));
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.User.FirstName)
            .ThenBy(x => x.User.LastName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new DoctorListItemResponse
            {
                DoctorId = x.Doctor.Id,
                UserId = x.User.Id,
                FullName = x.User.FirstName + " " + x.User.LastName,
                Specialization = x.Doctor.Specialization,
                Qualification = x.Doctor.Qualification,
                YearsOfExperience = x.Doctor.YearsOfExperience,
                ClinicAddress = x.Doctor.ClinicAddress
            })
            .ToListAsync();

        return new PagedDoctorsResponse
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<DoctorProfileResponse?> UpdateAsync(
    int userId,
    UpdateDoctorProfileRequest request)
    {
        var doctor = await _context.Doctors
            .FirstOrDefaultAsync(d => d.UserId == userId);

        if (doctor is null)
            return null;

        doctor.Specialization = request.Specialization;
        doctor.LicenseNumber = request.LicenseNumber;
        doctor.Qualification = request.Qualification;
        doctor.YearsOfExperience = request.YearsOfExperience;
        doctor.ClinicAddress = request.ClinicAddress;

        await _context.SaveChangesAsync();

        return await GetByUserIdAsync(userId);
    }

}