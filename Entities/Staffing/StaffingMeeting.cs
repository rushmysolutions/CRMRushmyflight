using System.ComponentModel.DataAnnotations;

namespace RushMyBookings.Crm.Entities.Staffing;

public class StaffingMeeting
{
    public int MeetingId { get; set; }

    public int AccountId { get; set; }

    public int? ContactId { get; set; }

    public int OwnerEmployeeId { get; set; }

    public DateTime? PlannedAt { get; set; }

    public DateTime? ActualAt { get; set; }

    [MaxLength(300)]
    public string? VenueOrUrl { get; set; }

    [MaxLength(500)]
    public string? Attendees { get; set; }

    [MaxLength(500)]
    public string Purpose { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Outcome { get; set; }

    [MaxLength(1000)]
    public string? ActionItems { get; set; }

    public DateOnly? FollowUpDate { get; set; }

    [MaxLength(20)]
    public string Status { get; set; } = StaffingMeetingStatuses.Scheduled;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CreatedByEmployeeId { get; set; }

    public StaffingAccount? Account { get; set; }
}
