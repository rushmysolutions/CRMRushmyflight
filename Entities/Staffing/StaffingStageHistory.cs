using System.ComponentModel.DataAnnotations;

namespace RushMyBookings.Crm.Entities.Staffing;

/// <summary>Immutable pipeline stage change — never update or delete rows.</summary>
public class StaffingStageHistory
{
    public int StageHistoryId { get; set; }

    public int AccountId { get; set; }

    public int? OpportunityId { get; set; }

    [MaxLength(40)]
    public string? FromStage { get; set; }

    [MaxLength(40)]
    public string ToStage { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Reason { get; set; }

    [MaxLength(500)]
    public string? NextAction { get; set; }

    public int ChangedByEmployeeId { get; set; }

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    public StaffingAccount? Account { get; set; }
}
