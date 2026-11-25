using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using RushMyBookings.Crm.Entities.Staffing;

namespace RushMyBookings.Crm.ViewModels.Staffing;

public class StaffingAccountListItem
{
    public int AccountId { get; set; }
    public string AccountCode { get; set; } = "";
    public string CompanyName { get; set; } = "";
    public string AccountType { get; set; } = "";
    public string AccountTypeLabel { get; set; } = "";
    public string PipelineStage { get; set; } = "";
    public string PipelineStageLabel { get; set; } = "";
    public string Status { get; set; } = "";
    public string City { get; set; } = "";
    public string Priority { get; set; } = "";
    public int AssignedBdmEmployeeId { get; set; }
    public string AssignedBdmName { get; set; } = "";
    public DateTime UpdatedAt { get; set; }
    public DateOnly? NextFollowUp { get; set; }
}

public class StaffingAccountEditViewModel
{
    public int AccountId { get; set; }

    [Display(Name = "Company name")]
    [Required, MaxLength(200)]
    public string CompanyName { get; set; } = "";

    [MaxLength(200)]
    public string? Website { get; set; }

    [MaxLength(100)]
    public string? Industry { get; set; }

    [Required, Display(Name = "Account type")]
    public string AccountType { get; set; } = StaffingAccountTypes.DirectClient;

    [MaxLength(100)]
    public string? City { get; set; }

    [MaxLength(100)]
    public string? Source { get; set; }

    [Display(Name = "Assigned BDM")]
    public int AssignedBdmEmployeeId { get; set; }

    public string Status { get; set; } = StaffingAccountStatuses.Active;

    public string Priority { get; set; } = "Normal";

    [Display(Name = "Pipeline stage")]
    public string PipelineStage { get; set; } = StaffingPipelineStages.Research;

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public List<SelectListItem> BdmOptions { get; set; } = [];
    public List<SelectListItem> AccountTypeOptions { get; set; } = [];
    public List<SelectListItem> StageOptions { get; set; } = [];
    public List<SelectListItem> StatusOptions { get; set; } = [];
    public List<SelectListItem> PriorityOptions { get; set; } = [];
}

public class StaffingContactEditViewModel
{
    public int ContactId { get; set; }
    public int AccountId { get; set; }

    [Required, MaxLength(120), Display(Name = "Full name")]
    public string FullName { get; set; } = "";

    [MaxLength(120)]
    public string? Title { get; set; }

    [MaxLength(80)]
    public string? Department { get; set; }

    [EmailAddress, MaxLength(160)]
    public string? Email { get; set; }

    [MaxLength(40)]
    public string? Phone { get; set; }

    [MaxLength(300), Display(Name = "LinkedIn URL")]
    public string? LinkedInUrl { get; set; }

    [MaxLength(40), Display(Name = "Preferred contact")]
    public string? PreferredContactMethod { get; set; }

    [MaxLength(200), Display(Name = "Consent / prefs")]
    public string? ConsentNotes { get; set; }

    public bool IsPrimary { get; set; }
}

public class StaffingAccountDetailViewModel
{
    public StaffingAccountListItem Account { get; set; } = new();
    public IReadOnlyList<StaffingContactEditViewModel> Contacts { get; set; } = [];
    public IReadOnlyList<TimelineItemViewModel> Timeline { get; set; } = [];
    public IReadOnlyList<StaffingMeetingListItem> Meetings { get; set; } = [];
    public IReadOnlyList<StaffingTaskListItem> Tasks { get; set; } = [];
    public IReadOnlyList<StaffingDocumentListItem> Documents { get; set; } = [];
    public VendorOnboardingEditViewModel? Onboarding { get; set; }
    public IReadOnlyList<StageHistoryItem> StageHistory { get; set; } = [];
    public string? DuplicateWarning { get; set; }
}

public class TimelineItemViewModel
{
    public DateTime At { get; set; }
    public string Kind { get; set; } = "";
    public string Title { get; set; } = "";
    public string Detail { get; set; } = "";
    public string Actor { get; set; } = "";
}

public class StageHistoryItem
{
    public DateTime ChangedAt { get; set; }
    public string? FromStage { get; set; }
    public string ToStage { get; set; } = "";
    public string? Reason { get; set; }
    public string? NextAction { get; set; }
    public string ChangedBy { get; set; } = "";
}

public class ChangeStageViewModel
{
    public int AccountId { get; set; }

    [Required]
    public string ToStage { get; set; } = "";

    [MaxLength(500)]
    public string? Reason { get; set; }

    [MaxLength(500), Display(Name = "Next action")]
    public string? NextAction { get; set; }

    public List<SelectListItem> StageOptions { get; set; } = [];
}

public class StaffingActivityEditViewModel
{
    public int ActivityId { get; set; }
    public int AccountId { get; set; }

    [Required, Display(Name = "Activity type")]
    public string ActivityType { get; set; } = StaffingActivityTypes.OutboundCall;

    public int? ContactId { get; set; }

    [Required, Display(Name = "When")]
    public DateTime ActivityAt { get; set; } = DateTime.Now;

    [MaxLength(40)]
    public string? Channel { get; set; }

    [MaxLength(200)]
    public string? Outcome { get; set; }

    [Required, MaxLength(2000)]
    public string Summary { get; set; } = "";

    [MaxLength(500), Display(Name = "Supporting link")]
    public string? SupportingLink { get; set; }

    [MaxLength(500), Display(Name = "Next step")]
    public string? NextStep { get; set; }

    [Display(Name = "Next due date")]
    public DateOnly? NextDueDate { get; set; }

    public bool IsSelfReported { get; set; } = true;

    public string? AccountName { get; set; }
    public List<SelectListItem> AccountOptions { get; set; } = [];
    public List<SelectListItem> ContactOptions { get; set; } = [];
    public List<SelectListItem> ActivityTypeOptions { get; set; } = [];
}

public class StaffingActivityListItem
{
    public int ActivityId { get; set; }
    public int AccountId { get; set; }
    public string AccountName { get; set; } = "";
    public string ActivityType { get; set; } = "";
    public string ActivityTypeLabel { get; set; } = "";
    public DateTime ActivityAt { get; set; }
    public string Summary { get; set; } = "";
    public string? Outcome { get; set; }
    public string OwnerName { get; set; } = "";
    public bool IsSelfReported { get; set; }
}

public class StaffingMeetingEditViewModel
{
    public int MeetingId { get; set; }
    public int AccountId { get; set; }
    public int? ContactId { get; set; }

    [Display(Name = "Planned date/time")]
    public DateTime? PlannedAt { get; set; }

    [Display(Name = "Actual date/time")]
    public DateTime? ActualAt { get; set; }

    [MaxLength(300), Display(Name = "Venue or meeting URL")]
    public string? VenueOrUrl { get; set; }

    [MaxLength(500)]
    public string? Attendees { get; set; }

    [Required, MaxLength(500)]
    public string Purpose { get; set; } = "";

    [MaxLength(2000)]
    public string? Outcome { get; set; }

    [MaxLength(1000), Display(Name = "Action items")]
    public string? ActionItems { get; set; }

    [Display(Name = "Follow-up date")]
    public DateOnly? FollowUpDate { get; set; }

    public string Status { get; set; } = StaffingMeetingStatuses.Scheduled;

    public string? AccountName { get; set; }
    public List<SelectListItem> AccountOptions { get; set; } = [];
    public List<SelectListItem> ContactOptions { get; set; } = [];
}

public class StaffingMeetingListItem
{
    public int MeetingId { get; set; }
    public int AccountId { get; set; }
    public string AccountName { get; set; } = "";
    public DateTime? PlannedAt { get; set; }
    public DateTime? ActualAt { get; set; }
    public string Purpose { get; set; } = "";
    public string Status { get; set; } = "";
    public string? Outcome { get; set; }
    public string OwnerName { get; set; } = "";
}

public class StaffingTaskEditViewModel
{
    public int TaskId { get; set; }
    public int AccountId { get; set; }

    [Required, MaxLength(300)]
    public string Title { get; set; } = "";

    [MaxLength(2000)]
    public string? Details { get; set; }

    [Required, Display(Name = "Due date")]
    public DateOnly DueDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

    public string Status { get; set; } = StaffingTaskStatuses.Open;
    public string Priority { get; set; } = StaffingTaskPriorities.Normal;
    public bool ReminderEnabled { get; set; } = true;

    public int OwnerEmployeeId { get; set; }
    public string? AccountName { get; set; }
    public List<SelectListItem> AccountOptions { get; set; } = [];
    public List<SelectListItem> PriorityOptions { get; set; } = [];
}

public class StaffingTaskListItem
{
    public int TaskId { get; set; }
    public int AccountId { get; set; }
    public string AccountName { get; set; } = "";
    public string Title { get; set; } = "";
    public DateOnly DueDate { get; set; }
    public string Status { get; set; } = "";
    public string Priority { get; set; } = "";
    public string OwnerName { get; set; } = "";
    public bool IsOverdue { get; set; }
}

public class VendorOnboardingEditViewModel
{
    public int OnboardingId { get; set; }
    public int AccountId { get; set; }

    [Display(Name = "Vendor kind")]
    public string VendorKind { get; set; } = StaffingAccountTypes.MasterVendor;

    public string Stage { get; set; } = VendorOnboardingStages.NotStarted;

    [MaxLength(300), Display(Name = "Portal URL")]
    public string? PortalUrl { get; set; }

    [Display(Name = "Submission date")]
    public DateOnly? SubmissionDate { get; set; }

    [MaxLength(160), Display(Name = "Decision-maker")]
    public string? DecisionMaker { get; set; }

    [MaxLength(80), Display(Name = "Reference no.")]
    public string? ReferenceNumber { get; set; }

    [Display(Name = "Approval date")]
    public DateOnly? ApprovalDate { get; set; }

    [Display(Name = "Renewal date")]
    public DateOnly? RenewalDate { get; set; }

    [MaxLength(100), Display(Name = "Commercial model")]
    public string? CommercialModel { get; set; }

    [MaxLength(200), Display(Name = "Payment terms")]
    public string? PaymentTerms { get; set; }

    [MaxLength(200), Display(Name = "Contract validity")]
    public string? ContractValidity { get; set; }

    [MaxLength(500), Display(Name = "Sub-vendor restrictions")]
    public string? SubVendorRestrictions { get; set; }

    [MaxLength(1000), Display(Name = "Checklist notes")]
    public string? ChecklistNotes { get; set; }

    public string? AccountName { get; set; }
    public List<SelectListItem> StageOptions { get; set; } = [];
    public List<SelectListItem> VendorKindOptions { get; set; } = [];
}

public class StaffingDocumentListItem
{
    public int DocumentId { get; set; }
    public string DocumentType { get; set; } = "";
    public string OriginalFileName { get; set; } = "";
    public DateTime UploadedAt { get; set; }
    public string UploadedBy { get; set; } = "";
    public string? Notes { get; set; }
}

public class StaffingDocumentUploadViewModel
{
    public int AccountId { get; set; }
    public int? OnboardingId { get; set; }

    [Required, Display(Name = "Document type")]
    public string DocumentType { get; set; } = "Company profile";

    [MaxLength(300)]
    public string? Notes { get; set; }

    [Required]
    public IFormFile? File { get; set; }
}

public class OwnerDashboardViewModel
{
    public DateOnly FromDate { get; set; }
    public DateOnly ToDate { get; set; }
    public int? BdmEmployeeId { get; set; }
    public string? AccountType { get; set; }
    public string? PipelineStage { get; set; }

    public int CompaniesApproached { get; set; }
    public int ClientMeetingsCompleted { get; set; }
    public int VendorApprovals { get; set; }
    public int OpenRequirements { get; set; }
    public int OverdueFollowUps { get; set; }

    public IReadOnlyList<FunnelStageCount> Funnel { get; set; } = [];
    public IReadOnlyList<string> Alerts { get; set; } = [];
    public List<SelectListItem> BdmOptions { get; set; } = [];
    public List<SelectListItem> AccountTypeOptions { get; set; } = [];
    public List<SelectListItem> StageOptions { get; set; } = [];
}

public class FunnelStageCount
{
    public string Stage { get; set; } = "";
    public string Label { get; set; } = "";
    public int Count { get; set; }
}

public class StaffingReportRow
{
    public string Column1 { get; set; } = "";
    public string Column2 { get; set; } = "";
    public string Column3 { get; set; } = "";
    public string Column4 { get; set; } = "";
    public string Column5 { get; set; } = "";
    public string Column6 { get; set; } = "";
}

public class StaffingSaveResult
{
    public bool Ok { get; set; }
    public string Message { get; set; } = "";
    public int? Id { get; set; }
    public string? Warning { get; set; }

    public static StaffingSaveResult Success(string message, int? id = null, string? warning = null) =>
        new() { Ok = true, Message = message, Id = id, Warning = warning };

    public static StaffingSaveResult Fail(string message) =>
        new() { Ok = false, Message = message };
}
