using Microsoft.EntityFrameworkCore;
using Shifa.Application.DTOs.Patients;
using Shifa.Application.Interfaces.Patients;
using Shifa.Infrastructure.Persistence;

namespace Shifa.Infrastructure.Repositories.Patients;

public class PatientRepository : IPatientRepository
{
    private readonly ShifaDbContext _context;

    public PatientRepository(ShifaDbContext context)
    {
        _context = context;
    }

    public async Task<PatientProfileResponse?> GetByIdAsync(
        int patientId)
    {
        return await _context.Patients
            .AsNoTracking()
            .Where(p => p.Id == patientId)
            .Select(p => new PatientProfileResponse
            {
                PatientId = p.Id,
                DateOfBirth = p.DateOfBirth,
                Gender = p.Gender,
                BloodType = p.BloodType,
                Address = p.Address,
                EmergencyContactName = p.EmergencyContactName,
                EmergencyContactPhone = p.EmergencyContactPhone
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PatientProfileResponse?> GetByUserIdAsync(
        int userId)
    {
        return await _context.Patients
            .AsNoTracking()
            .Where(p => p.UserId == userId)
            .Select(p => new PatientProfileResponse
            {
                PatientId = p.Id,
                DateOfBirth = p.DateOfBirth,
                Gender = p.Gender,
                BloodType = p.BloodType,
                Address = p.Address,
                EmergencyContactName = p.EmergencyContactName,
                EmergencyContactPhone = p.EmergencyContactPhone
            })
            .FirstOrDefaultAsync();
    }


    public async Task<bool> UpdateAsync(
        int userId,
        UpdatePatientProfileRequest request)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (patient is null)
            return false;

        if (request.DateOfBirth.HasValue)
            patient.DateOfBirth = request.DateOfBirth.Value;

        if (request.Gender is not null)
            patient.Gender = request.Gender;

        if (request.BloodType is not null)
            patient.BloodType = request.BloodType;

        if (request.Address is not null)
            patient.Address = request.Address;

        if (request.EmergencyContactName is not null)
            patient.EmergencyContactName = request.EmergencyContactName;

        if (request.EmergencyContactPhone is not null)
            patient.EmergencyContactPhone = request.EmergencyContactPhone;

        await _context.SaveChangesAsync();

        return true;
    }

}