using RushMyBookings.Crm.ViewModels.Staffing;

namespace RushMyBookings.Crm.Services;

public interface IStaffingService
{
    Task<IReadOnlyList<StaffingAccountListItem>> GetAccountsAsync(
        int viewerEmployeeId, bool viewAll, string? q, string? stage, string? accountType, int? bdmId);

    Task<StaffingAccountEditViewModel?> GetAccountForEditAsync(int accountId, int viewerEmployeeId, bool viewAll);
    Task<StaffingAccountDetailViewModel?> GetAccountDetailAsync(int accountId, int viewerEmployeeId, bool viewAll);
    Task<StaffingSaveResult> CreateAccountAsync(StaffingAccountEditViewModel model, int actorEmployeeId);
    Task<StaffingSaveResult> UpdateAccountAsync(StaffingAccountEditViewModel model, int actorEmployeeId, bool viewAll);
    Task<StaffingSaveResult> ChangeStageAsync(ChangeStageViewModel model, int actorEmployeeId, bool viewAll);

    Task<StaffingSaveResult> SaveContactAsync(StaffingContactEditViewModel model, int actorEmployeeId, bool viewAll);

    Task<IReadOnlyList<StaffingActivityListItem>> GetActivitiesAsync(
        int viewerEmployeeId, bool viewAll, DateOnly? from, DateOnly? to, int? accountId);
    Task<StaffingSaveResult> LogActivityAsync(StaffingActivityEditViewModel model, int actorEmployeeId, bool viewAll);

    Task<IReadOnlyList<StaffingMeetingListItem>> GetMeetingsAsync(
        int viewerEmployeeId, bool viewAll, string? status, int? accountId);
    Task<StaffingMeetingEditViewModel?> GetMeetingForEditAsync(int meetingId, int viewerEmployeeId, bool viewAll);
    Task<StaffingSaveResult> SaveMeetingAsync(StaffingMeetingEditViewModel model, int actorEmployeeId, bool viewAll);
    Task<StaffingSaveResult> CompleteMeetingAsync(int meetingId, string outcome, string? actionItems, DateOnly? followUp, int actorEmployeeId, bool viewAll);

    Task<IReadOnlyList<StaffingTaskListItem>> GetTasksAsync(
        int viewerEmployeeId, bool viewAll, bool overdueOnly, int? accountId);
    Task<StaffingSaveResult> SaveTaskAsync(StaffingTaskEditViewModel model, int actorEmployeeId, bool viewAll);
    Task<StaffingSaveResult> CompleteTaskAsync(int taskId, int actorEmployeeId, bool viewAll);

    Task<VendorOnboardingEditViewModel?> GetOnboardingAsync(int accountId, int viewerEmployeeId, bool viewAll);
    Task<StaffingSaveResult> SaveOnboardingAsync(VendorOnboardingEditViewModel model, int actorEmployeeId, bool viewAll);

    Task<StaffingSaveResult> AddDocumentAsync(StaffingDocumentUploadViewModel model, int actorEmployeeId, bool viewAll);
    Task<(Stream? Stream, string? FileName, string? ContentType)> OpenDocumentAsync(int documentId, int viewerEmployeeId, bool viewAll);

    Task<OwnerDashboardViewModel> GetOwnerDashboardAsync(DateOnly from, DateOnly to, int? bdmId, string? accountType, string? stage);
    Task<IReadOnlyList<StaffingMeetingListItem>> GetCompletedMeetingsForDashboardAsync(DateOnly from, DateOnly to, int? bdmId);
    Task<IReadOnlyList<StaffingAccountListItem>> GetAccountsForDashboardAsync(DateOnly from, DateOnly to, int? bdmId, string? accountType);

    Task BindAccountLookupsAsync(StaffingAccountEditViewModel model, int currentEmployeeId, bool isOwner);
    Task BindActivityLookupsAsync(StaffingActivityEditViewModel model, int viewerEmployeeId, bool viewAll);
    Task BindMeetingLookupsAsync(StaffingMeetingEditViewModel model, int viewerEmployeeId, bool viewAll);
    Task BindTaskLookupsAsync(StaffingTaskEditViewModel model, int viewerEmployeeId, bool viewAll);

    Task<IReadOnlyList<StaffingReportRow>> GetDailyActivityReportAsync(DateOnly day, int? bdmId, int viewerEmployeeId, bool viewAll);
    Task<IReadOnlyList<StaffingReportRow>> GetOverdueTasksReportAsync(int? bdmId, int viewerEmployeeId, bool viewAll);
    Task<IReadOnlyList<StaffingReportRow>> GetOnboardingStatusReportAsync(int viewerEmployeeId, bool viewAll);
    Task<IReadOnlyList<StaffingReportRow>> GetFunnelReportAsync(DateOnly from, DateOnly to, int? bdmId);

    Task<Dictionary<int, string>> GetEmployeeNameMapAsync();
}
