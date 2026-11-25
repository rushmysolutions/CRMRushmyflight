using System.ComponentModel.DataAnnotations;

namespace RushMyBookings.Crm.Entities.Staffing;

public class StaffingOpportunity
{
    public int OpportunityId { get; set; }

    public int AccountId { get; set; }

    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public int OwnerEmployeeId { get; set; }

    [MaxLength(30)]
    public string ClientType { get; set; } = StaffingAccountTypes.DirectClient;

    [MaxLength(40)]
    public string ExpectedService { get; set; } = "Both";

    [MaxLength(40)]
    public string Stage { get; set; } = StaffingPipelineStages.Research;

    public int? ProbabilityPercent { get; set; }

    public DateOnly? ExpectedStartDate { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }

    [MaxLength(500)]
    public string? NextAction { get; set; }

    public DateOnly? NextActionDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CreatedByEmployeeId { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public StaffingAccount? Account { get; set; }
}
