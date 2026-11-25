using System.ComponentModel.DataAnnotations;

namespace RushMyBookings.Crm.Entities.Staffing;

public class StaffingActivity
{
    public int ActivityId { get; set; }

    public int AccountId { get; set; }

    public int? ContactId { get; set; }

    public int OwnerEmployeeId { get; set; }

    [MaxLength(40)]
    public string ActivityType { get; set; } = StaffingActivityTypes.OutboundCall;

    public DateTime ActivityAt { get; set; } = DateTime.UtcNow;

    [MaxLength(40)]
    public string? Channel { get; set; }

    [MaxLength(200)]
    public string? Outcome { get; set; }

    [MaxLength(2000)]
    public string Summary { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? SupportingLink { get; set; }

    [MaxLength(500)]
    public string? NextStep { get; set; }

    public DateOnly? NextDueDate { get; set; }

    /// <summary>True when BDM typed the entry manually (still linked to account).</summary>
    public bool IsSelfReported { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public StaffingAccount? Account { get; set; }
}
