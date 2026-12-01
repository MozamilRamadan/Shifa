
namespace Shifa.Application.DTOs.Doctors;

public class DoctorListItemResponse
{
    public int DoctorId { get; set; }

    public int UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Specialization { get; set; } = string.Empty;

    public string? Qualification { get; set; }

    public int? YearsOfExperience { get; set; }

    public string? ClinicAddress { get; set; }
}
