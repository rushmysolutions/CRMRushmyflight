using System.ComponentModel.DataAnnotations;

namespace RushMyBookings.Crm.Entities.Staffing;

public class StaffingAccount
{
    public int AccountId { get; set; }

    [MaxLength(40)]
    public string AccountCode { get; set; } = string.Empty;

    [MaxLength(200)]
    public string CompanyName { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Website { get; set; }

    [MaxLength(100)]
    public string? Industry { get; set; }

    [MaxLength(30)]
    public string AccountType { get; set; } = StaffingAccountTypes.DirectClient;

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(100)]
    public string? Source { get; set; }

    public int AssignedBdmEmployeeId { get; set; }

    [MaxLength(20)]
    public string Status { get; set; } = StaffingAccountStatuses.Active;

    [MaxLength(20)]
    public string Priority { get; set; } = "Normal";

    [MaxLength(40)]
    public string PipelineStage { get; set; } = StaffingPipelineStages.Research;

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CreatedByEmployeeId { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public int? UpdatedByEmployeeId { get; set; }

    public ICollection<StaffingContact> Contacts { get; set; } = new List<StaffingContact>();
    public ICollection<StaffingOpportunity> Opportunities { get; set; } = new List<StaffingOpportunity>();
    public ICollection<StaffingActivity> Activities { get; set; } = new List<StaffingActivity>();
    public ICollection<StaffingMeeting> Meetings { get; set; } = new List<StaffingMeeting>();
    public ICollection<StaffingTask> Tasks { get; set; } = new List<StaffingTask>();
    public ICollection<VendorOnboarding> Onboardings { get; set; } = new List<VendorOnboarding>();
    public ICollection<StaffingDocument> Documents { get; set; } = new List<StaffingDocument>();
    public ICollection<StaffingStageHistory> StageHistory { get; set; } = new List<StaffingStageHistory>();
}
