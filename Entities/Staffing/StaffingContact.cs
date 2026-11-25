using System.ComponentModel.DataAnnotations;

namespace RushMyBookings.Crm.Entities.Staffing;

public class StaffingContact
{
    public int ContactId { get; set; }

    public int AccountId { get; set; }

    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(120)]
    public string? Title { get; set; }

    [MaxLength(80)]
    public string? Department { get; set; }

    [MaxLength(160)]
    public string? Email { get; set; }

    [MaxLength(40)]
    public string? Phone { get; set; }

    [MaxLength(300)]
    public string? LinkedInUrl { get; set; }

    [MaxLength(40)]
    public string? PreferredContactMethod { get; set; }

    [MaxLength(200)]
    public string? ConsentNotes { get; set; }

    public bool IsPrimary { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CreatedByEmployeeId { get; set; }

    public StaffingAccount? Account { get; set; }
}
