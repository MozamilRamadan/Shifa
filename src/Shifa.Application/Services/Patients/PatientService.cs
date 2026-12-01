using Shifa.Application.DTOs.Patients;
using Shifa.Application.Interfaces.Patients;

namespace Shifa.Application.Services.Patients;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _repository;

    public PatientService(IPatientRepository repository)
    {
        _repository = repository;
    }

    public Task<PatientProfileResponse?> GetByIdAsync(
        int patientId)
    {
        return _repository.GetByIdAsync(patientId);
    }

    public Task<PatientProfileResponse?> GetMyProfileAsync(
        int userId)
    {
        return _repository.GetByUserIdAsync(userId);
    }

    public async Task<bool> UpdateMyProfileAsync(
        int userId,
        UpdatePatientProfileRequest request)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid user ID.");

        ArgumentNullException.ThrowIfNull(request);

        if (request.DateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow))
            throw new ArgumentException(
                "Date of birth cannot be in the future.");

        return await _repository.UpdateAsync(userId, request);
    }

}