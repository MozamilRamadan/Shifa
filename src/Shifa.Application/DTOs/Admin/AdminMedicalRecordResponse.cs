
namespace Shifa.Application.DTOs.Admin;

public class AdminMedicalRecordResponse
{
    public int RecordId { get; set; }

    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string PatientEmail { get; set; } = string.Empty;

    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string DoctorEmail { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;
    public string Diagnosis { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Treatment { get; set; }
    public string? Prescription { get; set; }

    public DateTime RecordDate { get; set; }
    public DateTime CreatedAt { get; set; }

    public string Status { get; set; } = string.Empty;

    public int FilesCount { get; set; }
}
