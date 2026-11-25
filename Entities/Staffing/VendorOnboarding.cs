using System.ComponentModel.DataAnnotations;

namespace RushMyBookings.Crm.Entities.Staffing;

public class VendorOnboarding
{
    public int OnboardingId { get; set; }

    public int AccountId { get; set; }

    [MaxLength(30)]
    public string VendorKind { get; set; } = StaffingAccountTypes.MasterVendor;

    [MaxLength(40)]
    public string Stage { get; set; } = VendorOnboardingStages.NotStarted;

    [MaxLength(300)]
    public string? PortalUrl { get; set; }

    public DateOnly? SubmissionDate { get; set; }

    [MaxLength(160)]
    public string? DecisionMaker { get; set; }

    [MaxLength(80)]
    public string? ReferenceNumber { get; set; }

    public DateOnly? ApprovalDate { get; set; }

    public DateOnly? RenewalDate { get; set; }

    [MaxLength(100)]
    public string? CommercialModel { get; set; }

    [MaxLength(200)]
    public string? PaymentTerms { get; set; }

    [MaxLength(200)]
    public string? ContractValidity { get; set; }

    [MaxLength(500)]
    public string? SubVendorRestrictions { get; set; }

    [MaxLength(1000)]
    public string? ChecklistNotes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CreatedByEmployeeId { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public StaffingAccount? Account { get; set; }
}
