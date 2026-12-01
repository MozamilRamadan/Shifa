
using System.ComponentModel.DataAnnotations;

namespace Shifa.Application.DTOs.Patients;

public class UpdatePatientProfileRequest
{
    public DateOnly? DateOfBirth { get; set; }

    [StringLength(30)]
    public string? Gender { get; set; }

    [StringLength(20)]
    public string? BloodType { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    [StringLength(150)]
    public string? EmergencyContactName { get; set; }

    [Phone]
    [StringLength(30)]
    public string? EmergencyContactPhone { get; set; }
}
