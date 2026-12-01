
using System.ComponentModel.DataAnnotations;

namespace Shifa.Application.DTOs.Appointments;

public class CreateAppointmentRequest
{
    [Range(1, int.MaxValue)]
    public int DoctorId { get; set; }

    public DateTime StartAt { get; set; }

    public DateTime EndAt { get; set; }

    [StringLength(500)]
    public string? Reason { get; set; }
}
