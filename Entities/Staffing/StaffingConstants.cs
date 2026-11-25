namespace RushMyBookings.Crm.Entities.Staffing;

public static class StaffingAccountTypes
{
    public const string DirectClient = "DirectClient";
    public const string MasterVendor = "MasterVendor";
    public const string Other = "Other";

    public static readonly string[] All = [DirectClient, MasterVendor, Other];

    public static string DisplayName(string? type) => type switch
    {
        DirectClient => "Direct IT client",
        MasterVendor => "Master vendor",
        Other => "Other",
        _ => type ?? "—"
    };
}

public static class StaffingAccountStatuses
{
    public const string Active = "Active";
    public const string OnHold = "OnHold";
    public const string Inactive = "Inactive";

    public static readonly string[] All = [Active, OnHold, Inactive];
}

public static class StaffingPipelineStages
{
    public const string Research = "Research";
    public const string ContactIdentified = "ContactIdentified";
    public const string Contacted = "Contacted";
    public const string Responded = "Responded";
    public const string MeetingScheduled = "MeetingScheduled";
    public const string Qualified = "Qualified";
    public const string VendorOnboarding = "VendorOnboarding";
    public const string ApprovedVendor = "ApprovedVendor";
    public const string RequirementsReceived = "RequirementsReceived";
    public const string OnHold = "OnHold";
    public const string LostInactive = "LostInactive";

    public static readonly string[] All =
    [
        Research,
        ContactIdentified,
        Contacted,
        Responded,
        MeetingScheduled,
        Qualified,
        VendorOnboarding,
        ApprovedVendor,
        RequirementsReceived,
        OnHold,
        LostInactive
    ];

    public static string DisplayName(string? stage) => stage switch
    {
        Research => "Research",
        ContactIdentified => "Contact identified",
        Contacted => "Contacted",
        Responded => "Responded",
        MeetingScheduled => "Meeting scheduled",
        Qualified => "Qualified",
        VendorOnboarding => "Vendor onboarding",
        ApprovedVendor => "Approved vendor",
        RequirementsReceived => "Requirements received",
        OnHold => "On hold",
        LostInactive => "Lost / Inactive",
        _ => stage ?? "—"
    };
}

public static class StaffingActivityTypes
{
    public const string OutboundCall = "OutboundCall";
    public const string Email = "Email";
    public const string LinkedIn = "LinkedIn";
    public const string FollowUp = "FollowUp";
    public const string VirtualMeeting = "VirtualMeeting";
    public const string ClientVisit = "ClientVisit";
    public const string VendorPortal = "VendorPortal";
    public const string InternalCoordination = "InternalCoordination";

    public static readonly string[] All =
    [
        OutboundCall, Email, LinkedIn, FollowUp, VirtualMeeting,
        ClientVisit, VendorPortal, InternalCoordination
    ];

    public static string DisplayName(string? type) => type switch
    {
        OutboundCall => "Outbound call",
        Email => "Email",
        LinkedIn => "LinkedIn outreach",
        FollowUp => "Follow-up",
        VirtualMeeting => "Virtual meeting",
        ClientVisit => "Physical client visit",
        VendorPortal => "Vendor portal submission",
        InternalCoordination => "Internal coordination",
        _ => type ?? "—"
    };
}

public static class StaffingMeetingStatuses
{
    public const string Scheduled = "Scheduled";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All = [Scheduled, Completed, Cancelled];
}

public static class StaffingTaskStatuses
{
    public const string Open = "Open";
    public const string Done = "Done";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All = [Open, Done, Cancelled];
}

public static class StaffingTaskPriorities
{
    public const string Low = "Low";
    public const string Normal = "Normal";
    public const string High = "High";

    public static readonly string[] All = [Low, Normal, High];
}

public static class VendorOnboardingStages
{
    public const string NotStarted = "NotStarted";
    public const string Applied = "Applied";
    public const string DocumentsRequested = "DocumentsRequested";
    public const string UnderReview = "UnderReview";
    public const string Approved = "Approved";
    public const string Rejected = "Rejected";
    public const string OnHold = "OnHold";

    public static readonly string[] All =
    [
        NotStarted, Applied, DocumentsRequested, UnderReview, Approved, Rejected, OnHold
    ];

    public static string DisplayName(string? stage) => stage switch
    {
        NotStarted => "Not started",
        Applied => "Applied",
        DocumentsRequested => "Documents requested",
        UnderReview => "Under review",
        Approved => "Approved",
        Rejected => "Rejected",
        OnHold => "On hold",
        _ => stage ?? "—"
    };
}
