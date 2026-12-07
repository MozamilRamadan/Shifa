using Shifa.Application.DTOs.Doctors;
using Shifa.Application.Exceptions;
using Shifa.Application.Interfaces.Doctors;

namespace Shifa.Application.Services.Doctors;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _repository;

    public DoctorService(IDoctorRepository repository)
    {
        _repository = repository;
    }

    public Task<DoctorProfileResponse?> GetMyProfileAsync(int userId)
    {
        return _repository.GetByUserIdAsync(userId);
    }

    public async Task<DoctorProfileResponse> CreateProfileAsync(
        int userId,
        CreateDoctorProfileRequest request)
    {
        if (await _repository.GetByUserIdAsync(userId) is not null)
            throw new ConflictException("Doctor profile already exists.");

        if (await _repository.LicenseNumberExistsAsync(request.LicenseNumber))
            throw new ConflictException(
                "License number already exists.");

        var profile = await _repository.CreateAsync(userId, request);

        return profile ?? throw new InvalidOperationException(
            "Failed to create doctor profile.");
    }

    public async Task<PagedDoctorsResponse> SearchAsync(
        string? searchTerm,
        string? specialization,
        int pageNumber,
        int pageSize)
    {
        if (pageNumber < 1)
            throw new ArgumentException(
                "Page number must be greater than zero.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentException(
                "Page size must be between 1 and 100.");

        if (searchTerm?.Length > 100)
            throw new ArgumentException(
                "Search term cannot exceed 100 characters.");

        if (specialization?.Length > 150)
            throw new ArgumentException(
                "Specialization cannot exceed 150 characters.");

        return await _repository.SearchAsync(
            searchTerm,
            specialization,
            pageNumber,
            pageSize);
    }

    public async Task<DoctorProfileResponse> UpdateMyProfileAsync(
    int userId,
    UpdateDoctorProfileRequest request)
    {
        var existingProfile = await _repository.GetByUserIdAsync(userId);

        if (existingProfile is null)
            throw new KeyNotFoundException("Doctor profile not found.");

        if (!string.Equals(
                existingProfile.LicenseNumber,
                request.LicenseNumber,
                StringComparison.OrdinalIgnoreCase) &&
            await _repository.LicenseNumberExistsAsync(request.LicenseNumber))
        {
            throw new ConflictException("License number already exists.");
        }

        var updatedProfile = await _repository.UpdateAsync(userId, request);

        return updatedProfile ?? throw new InvalidOperationException(
            "Failed to update doctor profile.");
    }



}