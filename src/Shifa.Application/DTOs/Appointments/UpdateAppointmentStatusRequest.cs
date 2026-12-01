
using System.ComponentModel.DataAnnotations;

namespace Shifa.Application.DTOs.Appointments;

public class UpdateAppointmentStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Notes { get; set; }
}
