using System.ComponentModel.DataAnnotations;

namespace RushMyBookings.Crm.Entities.Staffing;

public class StaffingDocument
{
    public int DocumentId { get; set; }

    public int AccountId { get; set; }

    public int? OnboardingId { get; set; }

    [MaxLength(80)]
    public string DocumentType { get; set; } = "Other";

    [MaxLength(200)]
    public string OriginalFileName { get; set; } = string.Empty;

    [MaxLength(260)]
    public string StoredFileName { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    public int UploadedByEmployeeId { get; set; }

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(300)]
    public string? Notes { get; set; }

    public StaffingAccount? Account { get; set; }
}
