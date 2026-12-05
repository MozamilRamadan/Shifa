
namespace Shifa.Application.DTOs.Admin;

public class AdminPatientResponse
{
    public int PatientId { get; set; }
    public int UserId { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public DateOnly? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public string? BloodType { get; set; }
    public string? Address { get; set; }

    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
