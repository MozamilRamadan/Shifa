using Shifa.Application.DTOs.Doctors;

namespace Shifa.Application.Interfaces.Doctors;

public interface IDoctorService
{
    Task<DoctorProfileResponse?> GetMyProfileAsync(int userId);

    Task<DoctorProfileResponse> CreateProfileAsync(
        int userId,
        CreateDoctorProfileRequest request);

    Task<PagedDoctorsResponse> SearchAsync(
        string? searchTerm,
        string? specialization,
        int pageNumber,
        int pageSize);

    Task<DoctorProfileResponse> UpdateMyProfileAsync(
    int userId,
    UpdateDoctorProfileRequest request);

}