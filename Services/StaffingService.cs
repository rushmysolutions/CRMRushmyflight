using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RushMyBookings.Crm.Data;
using RushMyBookings.Crm.Entities.Attendance;
using RushMyBookings.Crm.Entities.Staffing;
using RushMyBookings.Crm.ViewModels.Staffing;

namespace RushMyBookings.Crm.Services;

public class StaffingService(
    StaffingDbContext db,
    AttendanceDbContext attendanceDb,
    IWebHostEnvironment env) : IStaffingService
{
    private const string UploadSubPath = "uploads/staffing";

    // Schema/roles are NOT auto-created. Run Scripts/IT_Staffing_Phase1_Schema.sql manually.

    public async Task<Dictionary<int, string>> GetEmployeeNameMapAsync()
    {
        return await attendanceDb.Employees.AsNoTracking()
            .Select(e => new { e.EmployeeId, Name = e.FirstName + " " + (e.LastName ?? "") })
            .ToDictionaryAsync(x => x.EmployeeId, x => x.Name.Trim());
    }

    private async Task<bool> CanSeeAccountAsync(int accountId, int viewerEmployeeId, bool viewAll)
    {
        if (viewAll) return await db.Accounts.AnyAsync(a => a.AccountId == accountId);
        return await db.Accounts.AnyAsync(a =>
            a.AccountId == accountId && a.AssignedBdmEmployeeId == viewerEmployeeId);
    }

    private static string NormalizeDomain(string? website)
    {
        if (string.IsNullOrWhiteSpace(website)) return "";
        var w = website.Trim().ToLowerInvariant()
            .Replace("https://", "").Replace("http://", "").TrimEnd('/');
        var slash = w.IndexOf('/');
        if (slash > 0) w = w[..slash];
        if (w.StartsWith("www.")) w = w[4..];
        return w;
    }

    private static string NormalizeName(string name) =>
        string.Join(" ", name.Trim().ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));

    // ----- Accounts -----

    public async Task<IReadOnlyList<StaffingAccountListItem>> GetAccountsAsync(
        int viewerEmployeeId, bool viewAll, string? q, string? stage, string? accountType, int? bdmId)
    {
        var names = await GetEmployeeNameMapAsync();
        var query = db.Accounts.AsNoTracking().AsQueryable();

        if (!viewAll)
            query = query.Where(a => a.AssignedBdmEmployeeId == viewerEmployeeId);
        else if (bdmId.HasValue)
            query = query.Where(a => a.AssignedBdmEmployeeId == bdmId.Value);

        if (!string.IsNullOrWhiteSpace(stage))
            query = query.Where(a => a.PipelineStage == stage);
        if (!string.IsNullOrWhiteSpace(accountType))
            query = query.Where(a => a.AccountType == accountType);
        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(a =>
                a.CompanyName.Contains(term) ||
                a.AccountCode.Contains(term) ||
                (a.City != null && a.City.Contains(term)));
        }

        var rows = await query.OrderByDescending(a => a.UpdatedAt).Take(500).ToListAsync();

        var accountIds = rows.Select(r => r.AccountId).ToList();
        var nextTasks = await db.Tasks.AsNoTracking()
            .Where(t => accountIds.Contains(t.AccountId) && t.Status == StaffingTaskStatuses.Open)
            .GroupBy(t => t.AccountId)
            .Select(g => new { AccountId = g.Key, Next = g.Min(t => t.DueDate) })
            .ToDictionaryAsync(x => x.AccountId, x => x.Next);

        return rows.Select(a => new StaffingAccountListItem
        {
            AccountId = a.AccountId,
            AccountCode = a.AccountCode,
            CompanyName = a.CompanyName,
            AccountType = a.AccountType,
            AccountTypeLabel = StaffingAccountTypes.DisplayName(a.AccountType),
            PipelineStage = a.PipelineStage,
            PipelineStageLabel = StaffingPipelineStages.DisplayName(a.PipelineStage),
            Status = a.Status,
            City = a.City ?? "",
            Priority = a.Priority,
            AssignedBdmEmployeeId = a.AssignedBdmEmployeeId,
            AssignedBdmName = names.GetValueOrDefault(a.AssignedBdmEmployeeId, "#"+a.AssignedBdmEmployeeId),
            UpdatedAt = a.UpdatedAt,
            NextFollowUp = nextTasks.GetValueOrDefault(a.AccountId)
        }).ToList();
    }

    public async Task BindAccountLookupsAsync(StaffingAccountEditViewModel model, int currentEmployeeId, bool isOwner)
    {
        model.AccountTypeOptions = StaffingAccountTypes.All
            .Select(t => new SelectListItem(StaffingAccountTypes.DisplayName(t), t, t == model.AccountType)).ToList();
        model.StageOptions = StaffingPipelineStages.All
            .Select(s => new SelectListItem(StaffingPipelineStages.DisplayName(s), s, s == model.PipelineStage)).ToList();
        model.StatusOptions = StaffingAccountStatuses.All
            .Select(s => new SelectListItem(s, s, s == model.Status)).ToList();
        model.PriorityOptions =
        [
            new SelectListItem("Low", "Low", model.Priority == "Low"),
            new SelectListItem("Normal", "Normal", model.Priority == "Normal"),
            new SelectListItem("High", "High", model.Priority == "High")
        ];

        var bdms = await attendanceDb.Employees.AsNoTracking()
            .Include(e => e.Role)
            .Where(e => e.IsActive && (
                e.Role!.Code == AttendanceRoles.StaffingBdm ||
                e.Role.Code == AttendanceRoles.StaffingBdManager ||
                e.Role.Code == AttendanceRoles.SystemAdministrator ||
                e.EmployeeId == currentEmployeeId ||
                (model.AssignedBdmEmployeeId > 0 && e.EmployeeId == model.AssignedBdmEmployeeId)))
            .OrderBy(e => e.FirstName)
            .ToListAsync();

        model.BdmOptions = bdms.Select(e => new SelectListItem(
            e.FullName + " (" + (e.RoleCode) + ")",
            e.EmployeeId.ToString(),
            e.EmployeeId == (model.AssignedBdmEmployeeId > 0 ? model.AssignedBdmEmployeeId : currentEmployeeId)
        )).ToList();

        if (model.AssignedBdmEmployeeId == 0)
            model.AssignedBdmEmployeeId = currentEmployeeId;
    }

    public async Task<StaffingAccountEditViewModel?> GetAccountForEditAsync(int accountId, int viewerEmployeeId, bool viewAll)
    {
        if (!await CanSeeAccountAsync(accountId, viewerEmployeeId, viewAll)) return null;

        var a = await db.Accounts.AsNoTracking().FirstOrDefaultAsync(x => x.AccountId == accountId);
        if (a is null) return null;

        return new StaffingAccountEditViewModel
        {
            AccountId = a.AccountId,
            CompanyName = a.CompanyName,
            Website = a.Website,
            Industry = a.Industry,
            AccountType = a.AccountType,
            City = a.City,
            Source = a.Source,
            AssignedBdmEmployeeId = a.AssignedBdmEmployeeId,
            Status = a.Status,
            Priority = a.Priority,
            PipelineStage = a.PipelineStage,
            Notes = a.Notes
        };
    }

    public async Task<StaffingSaveResult> CreateAccountAsync(StaffingAccountEditViewModel model, int actorEmployeeId)
    {
        var warning = await BuildDuplicateWarningAsync(model.CompanyName, model.Website, null, null);

        var code = "STA" + DateTime.UtcNow.ToString("yyMMddHHmmss") + Random.Shared.Next(10, 99);
        var account = new StaffingAccount
        {
            AccountCode = code,
            CompanyName = model.CompanyName.Trim(),
            Website = model.Website?.Trim(),
            Industry = model.Industry?.Trim(),
            AccountType = model.AccountType,
            City = model.City?.Trim(),
            Source = model.Source?.Trim(),
            AssignedBdmEmployeeId = model.AssignedBdmEmployeeId > 0 ? model.AssignedBdmEmployeeId : actorEmployeeId,
            Status = model.Status,
            Priority = string.IsNullOrWhiteSpace(model.Priority) ? "Normal" : model.Priority,
            PipelineStage = model.PipelineStage,
            Notes = model.Notes?.Trim(),
            CreatedAt = DateTime.UtcNow,
            CreatedByEmployeeId = actorEmployeeId,
            UpdatedAt = DateTime.UtcNow,
            UpdatedByEmployeeId = actorEmployeeId
        };

        db.Accounts.Add(account);
        await db.SaveChangesAsync();

        db.StageHistories.Add(new StaffingStageHistory
        {
            AccountId = account.AccountId,
            FromStage = null,
            ToStage = account.PipelineStage,
            Reason = "Account created",
            ChangedByEmployeeId = actorEmployeeId,
            ChangedAt = DateTime.UtcNow
        });

        await AddAuditAsync(actorEmployeeId, "Create", "Account", account.AccountId, account.AccountId, null, account.CompanyName);
        await db.SaveChangesAsync();

        return StaffingSaveResult.Success("Company saved.", account.AccountId, warning);
    }

    public async Task<StaffingSaveResult> UpdateAccountAsync(StaffingAccountEditViewModel model, int actorEmployeeId, bool viewAll)
    {
        if (!await CanSeeAccountAsync(model.AccountId, actorEmployeeId, viewAll))
            return StaffingSaveResult.Fail("Account not found or access denied.");

        var account = await db.Accounts.FirstOrDefaultAsync(a => a.AccountId == model.AccountId);
        if (account is null) return StaffingSaveResult.Fail("Account not found.");

        var warning = await BuildDuplicateWarningAsync(model.CompanyName, model.Website, model.AccountId, null);
        var oldStage = account.PipelineStage;

        account.CompanyName = model.CompanyName.Trim();
        account.Website = model.Website?.Trim();
        account.Industry = model.Industry?.Trim();
        account.AccountType = model.AccountType;
        account.City = model.City?.Trim();
        account.Source = model.Source?.Trim();
        if (viewAll)
            account.AssignedBdmEmployeeId = model.AssignedBdmEmployeeId;
        account.Status = model.Status;
        account.Priority = string.IsNullOrWhiteSpace(model.Priority) ? "Normal" : model.Priority;
        account.Notes = model.Notes?.Trim();
        account.UpdatedAt = DateTime.UtcNow;
        account.UpdatedByEmployeeId = actorEmployeeId;

        // Stage changes go through ChangeStageAsync so history is always recorded
        if (!string.Equals(oldStage, model.PipelineStage, StringComparison.Ordinal))
        {
            account.PipelineStage = model.PipelineStage;
            db.StageHistories.Add(new StaffingStageHistory
            {
                AccountId = account.AccountId,
                FromStage = oldStage,
                ToStage = model.PipelineStage,
                Reason = "Updated on edit",
                ChangedByEmployeeId = actorEmployeeId,
                ChangedAt = DateTime.UtcNow
            });
        }

        await AddAuditAsync(actorEmployeeId, "Update", "Account", account.AccountId, account.AccountId, oldStage, model.PipelineStage);
        await db.SaveChangesAsync();
        return StaffingSaveResult.Success("Company updated.", account.AccountId, warning);
    }

    public async Task<StaffingSaveResult> ChangeStageAsync(ChangeStageViewModel model, int actorEmployeeId, bool viewAll)
    {
        if (!await CanSeeAccountAsync(model.AccountId, actorEmployeeId, viewAll))
            return StaffingSaveResult.Fail("Account not found or access denied.");

        var account = await db.Accounts.FirstOrDefaultAsync(a => a.AccountId == model.AccountId);
        if (account is null) return StaffingSaveResult.Fail("Account not found.");

        var from = account.PipelineStage;
        account.PipelineStage = model.ToStage;
        account.UpdatedAt = DateTime.UtcNow;
        account.UpdatedByEmployeeId = actorEmployeeId;

        db.StageHistories.Add(new StaffingStageHistory
        {
            AccountId = account.AccountId,
            FromStage = from,
            ToStage = model.ToStage,
            Reason = model.Reason?.Trim(),
            NextAction = model.NextAction?.Trim(),
            ChangedByEmployeeId = actorEmployeeId,
            ChangedAt = DateTime.UtcNow
        });

        await AddAuditAsync(actorEmployeeId, "StageChange", "Account", account.AccountId, account.AccountId, from, model.ToStage);
        await db.SaveChangesAsync();
        return StaffingSaveResult.Success("Pipeline stage updated.");
    }

    private async Task<string?> BuildDuplicateWarningAsync(string companyName, string? website, int? excludeAccountId, string? email)
    {
        var warnings = new List<string>();
        var norm = NormalizeName(companyName);
        var domain = NormalizeDomain(website);

        var others = await db.Accounts.AsNoTracking()
            .Where(a => excludeAccountId == null || a.AccountId != excludeAccountId)
            .Select(a => new { a.CompanyName, a.Website })
            .ToListAsync();

        if (others.Any(a => NormalizeName(a.CompanyName) == norm))
            warnings.Add("A company with a similar name already exists.");

        if (!string.IsNullOrEmpty(domain) &&
            others.Any(a => NormalizeDomain(a.Website) == domain))
            warnings.Add("A company with the same website domain already exists.");

        if (!string.IsNullOrWhiteSpace(email))
        {
            var emailNorm = email.Trim().ToLowerInvariant();
            var emailHit = await db.Contacts.AsNoTracking()
                .AnyAsync(c => c.Email != null && c.Email.ToLower() == emailNorm);
            if (emailHit)
                warnings.Add("A contact with this email already exists.");
        }

        return warnings.Count == 0 ? null : string.Join(" ", warnings);
    }

    public async Task<StaffingAccountDetailViewModel?> GetAccountDetailAsync(int accountId, int viewerEmployeeId, bool viewAll)
    {
        if (!await CanSeeAccountAsync(accountId, viewerEmployeeId, viewAll)) return null;

        var names = await GetEmployeeNameMapAsync();
        var a = await db.Accounts.AsNoTracking().FirstAsync(x => x.AccountId == accountId);

        var contacts = await db.Contacts.AsNoTracking()
            .Where(c => c.AccountId == accountId && c.IsActive)
            .OrderByDescending(c => c.IsPrimary).ThenBy(c => c.FullName)
            .Select(c => new StaffingContactEditViewModel
            {
                ContactId = c.ContactId,
                AccountId = c.AccountId,
                FullName = c.FullName,
                Title = c.Title,
                Department = c.Department,
                Email = c.Email,
                Phone = c.Phone,
                LinkedInUrl = c.LinkedInUrl,
                PreferredContactMethod = c.PreferredContactMethod,
                ConsentNotes = c.ConsentNotes,
                IsPrimary = c.IsPrimary
            }).ToListAsync();

        var activities = await db.Activities.AsNoTracking()
            .Where(x => x.AccountId == accountId).OrderByDescending(x => x.ActivityAt).Take(50).ToListAsync();
        var meetings = await db.Meetings.AsNoTracking()
            .Where(x => x.AccountId == accountId).OrderByDescending(x => x.PlannedAt ?? x.CreatedAt).Take(50).ToListAsync();
        var tasks = await db.Tasks.AsNoTracking()
            .Where(x => x.AccountId == accountId).OrderBy(x => x.Status).ThenBy(x => x.DueDate).ToListAsync();
        var docs = await db.Documents.AsNoTracking()
            .Where(x => x.AccountId == accountId).OrderByDescending(x => x.UploadedAt).ToListAsync();
        var history = await db.StageHistories.AsNoTracking()
            .Where(x => x.AccountId == accountId).OrderByDescending(x => x.ChangedAt).ToListAsync();
        var onboarding = await db.Onboardings.AsNoTracking()
            .Where(x => x.AccountId == accountId).OrderByDescending(x => x.UpdatedAt).FirstOrDefaultAsync();

        var timeline = new List<TimelineItemViewModel>();
        foreach (var act in activities)
        {
            timeline.Add(new TimelineItemViewModel
            {
                At = act.ActivityAt,
                Kind = "Activity",
                Title = StaffingActivityTypes.DisplayName(act.ActivityType),
                Detail = act.Summary + (string.IsNullOrEmpty(act.Outcome) ? "" : " — " + act.Outcome),
                Actor = names.GetValueOrDefault(act.OwnerEmployeeId, "")
            });
        }
        foreach (var m in meetings)
        {
            timeline.Add(new TimelineItemViewModel
            {
                At = m.ActualAt ?? m.PlannedAt ?? m.CreatedAt,
                Kind = "Meeting",
                Title = m.Status + ": " + m.Purpose,
                Detail = m.Outcome ?? "",
                Actor = names.GetValueOrDefault(m.OwnerEmployeeId, "")
            });
        }
        foreach (var h in history)
        {
            timeline.Add(new TimelineItemViewModel
            {
                At = h.ChangedAt,
                Kind = "Stage",
                Title = (h.FromStage == null ? "Set to " : StaffingPipelineStages.DisplayName(h.FromStage) + " → ")
                        + StaffingPipelineStages.DisplayName(h.ToStage),
                Detail = h.Reason ?? "",
                Actor = names.GetValueOrDefault(h.ChangedByEmployeeId, "")
            });
        }
        foreach (var d in docs)
        {
            timeline.Add(new TimelineItemViewModel
            {
                At = d.UploadedAt,
                Kind = "Document",
                Title = d.DocumentType + ": " + d.OriginalFileName,
                Detail = d.Notes ?? "",
                Actor = names.GetValueOrDefault(d.UploadedByEmployeeId, "")
            });
        }

        VendorOnboardingEditViewModel? onboardingVm = null;
        if (onboarding is not null)
        {
            onboardingVm = MapOnboarding(onboarding, a.CompanyName);
        }

        return new StaffingAccountDetailViewModel
        {
            Account = new StaffingAccountListItem
            {
                AccountId = a.AccountId,
                AccountCode = a.AccountCode,
                CompanyName = a.CompanyName,
                AccountType = a.AccountType,
                AccountTypeLabel = StaffingAccountTypes.DisplayName(a.AccountType),
                PipelineStage = a.PipelineStage,
                PipelineStageLabel = StaffingPipelineStages.DisplayName(a.PipelineStage),
                Status = a.Status,
                City = a.City ?? "",
                Priority = a.Priority,
                AssignedBdmEmployeeId = a.AssignedBdmEmployeeId,
                AssignedBdmName = names.GetValueOrDefault(a.AssignedBdmEmployeeId, ""),
                UpdatedAt = a.UpdatedAt
            },
            Contacts = contacts,
            Timeline = timeline.OrderByDescending(t => t.At).ToList(),
            Meetings = meetings.Select(m => MapMeeting(m, a.CompanyName, names)).ToList(),
            Tasks = tasks.Select(t => MapTask(t, a.CompanyName, names)).ToList(),
            Documents = docs.Select(d => new StaffingDocumentListItem
            {
                DocumentId = d.DocumentId,
                DocumentType = d.DocumentType,
                OriginalFileName = d.OriginalFileName,
                UploadedAt = d.UploadedAt,
                UploadedBy = names.GetValueOrDefault(d.UploadedByEmployeeId, ""),
                Notes = d.Notes
            }).ToList(),
            Onboarding = onboardingVm,
            StageHistory = history.Select(h => new StageHistoryItem
            {
                ChangedAt = h.ChangedAt,
                FromStage = h.FromStage,
                ToStage = h.ToStage,
                Reason = h.Reason,
                NextAction = h.NextAction,
                ChangedBy = names.GetValueOrDefault(h.ChangedByEmployeeId, "")
            }).ToList()
        };
    }

    public async Task<StaffingSaveResult> SaveContactAsync(StaffingContactEditViewModel model, int actorEmployeeId, bool viewAll)
    {
        if (!await CanSeeAccountAsync(model.AccountId, actorEmployeeId, viewAll))
            return StaffingSaveResult.Fail("Account not found or access denied.");

        var warning = await BuildDuplicateWarningAsync("", null, null, model.Email);

        StaffingContact contact;
        if (model.ContactId == 0)
        {
            contact = new StaffingContact
            {
                AccountId = model.AccountId,
                CreatedAt = DateTime.UtcNow,
                CreatedByEmployeeId = actorEmployeeId
            };
            db.Contacts.Add(contact);
        }
        else
        {
            contact = await db.Contacts.FirstAsync(c => c.ContactId == model.ContactId && c.AccountId == model.AccountId);
        }

        contact.FullName = model.FullName.Trim();
        contact.Title = model.Title?.Trim();
        contact.Department = model.Department?.Trim();
        contact.Email = model.Email?.Trim();
        contact.Phone = model.Phone?.Trim();
        contact.LinkedInUrl = model.LinkedInUrl?.Trim();
        contact.PreferredContactMethod = model.PreferredContactMethod?.Trim();
        contact.ConsentNotes = model.ConsentNotes?.Trim();
        contact.IsPrimary = model.IsPrimary;
        contact.IsActive = true;

        if (model.IsPrimary)
        {
            var others = await db.Contacts.Where(c => c.AccountId == model.AccountId && c.ContactId != contact.ContactId).ToListAsync();
            foreach (var o in others) o.IsPrimary = false;
        }

        await db.SaveChangesAsync();
        return StaffingSaveResult.Success("Contact saved.", contact.ContactId, warning);
    }

    // ----- Activities -----

    public async Task BindActivityLookupsAsync(StaffingActivityEditViewModel model, int viewerEmployeeId, bool viewAll)
    {
        model.ActivityTypeOptions = StaffingActivityTypes.All
            .Select(t => new SelectListItem(StaffingActivityTypes.DisplayName(t), t, t == model.ActivityType)).ToList();

        var accounts = await GetAccountsAsync(viewerEmployeeId, viewAll, null, null, null, null);
        model.AccountOptions = accounts.Select(a => new SelectListItem(a.CompanyName, a.AccountId.ToString(), a.AccountId == model.AccountId)).ToList();

        if (model.AccountId > 0)
        {
            var contacts = await db.Contacts.AsNoTracking()
                .Where(c => c.AccountId == model.AccountId && c.IsActive)
                .OrderBy(c => c.FullName).ToListAsync();
            model.ContactOptions = contacts
                .Select(c => new SelectListItem(c.FullName, c.ContactId.ToString(), c.ContactId == model.ContactId)).ToList();
            model.ContactOptions.Insert(0, new SelectListItem("— None —", ""));
            model.AccountName = accounts.FirstOrDefault(a => a.AccountId == model.AccountId)?.CompanyName;
        }
    }

    public async Task<IReadOnlyList<StaffingActivityListItem>> GetActivitiesAsync(
        int viewerEmployeeId, bool viewAll, DateOnly? from, DateOnly? to, int? accountId)
    {
        var names = await GetEmployeeNameMapAsync();
        var query = db.Activities.AsNoTracking().AsQueryable();

        if (!viewAll)
            query = query.Where(a => a.OwnerEmployeeId == viewerEmployeeId);
        if (accountId.HasValue)
            query = query.Where(a => a.AccountId == accountId.Value);
        if (from.HasValue)
        {
            var start = from.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(a => a.ActivityAt >= start);
        }
        if (to.HasValue)
        {
            var end = to.Value.ToDateTime(TimeOnly.MaxValue);
            query = query.Where(a => a.ActivityAt <= end);
        }

        var rows = await query.OrderByDescending(a => a.ActivityAt).Take(300).ToListAsync();
        var accountIds = rows.Select(r => r.AccountId).Distinct().ToList();
        var accountNames = await db.Accounts.AsNoTracking()
            .Where(a => accountIds.Contains(a.AccountId))
            .ToDictionaryAsync(a => a.AccountId, a => a.CompanyName);

        return rows.Select(a => new StaffingActivityListItem
        {
            ActivityId = a.ActivityId,
            AccountId = a.AccountId,
            AccountName = accountNames.GetValueOrDefault(a.AccountId, ""),
            ActivityType = a.ActivityType,
            ActivityTypeLabel = StaffingActivityTypes.DisplayName(a.ActivityType),
            ActivityAt = a.ActivityAt,
            Summary = a.Summary,
            Outcome = a.Outcome,
            OwnerName = names.GetValueOrDefault(a.OwnerEmployeeId, ""),
            IsSelfReported = a.IsSelfReported
        }).ToList();
    }

    public async Task<StaffingSaveResult> LogActivityAsync(StaffingActivityEditViewModel model, int actorEmployeeId, bool viewAll)
    {
        if (!await CanSeeAccountAsync(model.AccountId, actorEmployeeId, viewAll))
            return StaffingSaveResult.Fail("Account not found or access denied.");

        var activity = new StaffingActivity
        {
            AccountId = model.AccountId,
            ContactId = model.ContactId,
            OwnerEmployeeId = actorEmployeeId,
            ActivityType = model.ActivityType,
            ActivityAt = model.ActivityAt,
            Channel = model.Channel?.Trim(),
            Outcome = model.Outcome?.Trim(),
            Summary = model.Summary.Trim(),
            SupportingLink = model.SupportingLink?.Trim(),
            NextStep = model.NextStep?.Trim(),
            NextDueDate = model.NextDueDate,
            IsSelfReported = model.IsSelfReported,
            CreatedAt = DateTime.UtcNow
        };
        db.Activities.Add(activity);

        // Optional follow-up task from next due date
        if (model.NextDueDate.HasValue && !string.IsNullOrWhiteSpace(model.NextStep))
        {
            db.Tasks.Add(new StaffingTask
            {
                AccountId = model.AccountId,
                OwnerEmployeeId = actorEmployeeId,
                Title = model.NextStep.Trim(),
                DueDate = model.NextDueDate.Value,
                Status = StaffingTaskStatuses.Open,
                Priority = StaffingTaskPriorities.Normal,
                ReminderEnabled = true,
                CreatedAt = DateTime.UtcNow,
                CreatedByEmployeeId = actorEmployeeId
            });
        }

        var account = await db.Accounts.FirstAsync(a => a.AccountId == model.AccountId);
        account.UpdatedAt = DateTime.UtcNow;
        account.UpdatedByEmployeeId = actorEmployeeId;

        await db.SaveChangesAsync();
        return StaffingSaveResult.Success("Activity logged.", activity.ActivityId);
    }

    // ----- Meetings -----

    public async Task BindMeetingLookupsAsync(StaffingMeetingEditViewModel model, int viewerEmployeeId, bool viewAll)
    {
        var accounts = await GetAccountsAsync(viewerEmployeeId, viewAll, null, null, null, null);
        model.AccountOptions = accounts.Select(a => new SelectListItem(a.CompanyName, a.AccountId.ToString(), a.AccountId == model.AccountId)).ToList();
        if (model.AccountId > 0)
        {
            var contacts = await db.Contacts.AsNoTracking()
                .Where(c => c.AccountId == model.AccountId && c.IsActive)
                .OrderBy(c => c.FullName).ToListAsync();
            model.ContactOptions = contacts
                .Select(c => new SelectListItem(c.FullName, c.ContactId.ToString(), c.ContactId == model.ContactId)).ToList();
            model.ContactOptions.Insert(0, new SelectListItem("— None —", ""));
            model.AccountName = accounts.FirstOrDefault(a => a.AccountId == model.AccountId)?.CompanyName;
        }
    }

    public async Task<IReadOnlyList<StaffingMeetingListItem>> GetMeetingsAsync(
        int viewerEmployeeId, bool viewAll, string? status, int? accountId)
    {
        var names = await GetEmployeeNameMapAsync();
        var query = db.Meetings.AsNoTracking().AsQueryable();
        if (!viewAll) query = query.Where(m => m.OwnerEmployeeId == viewerEmployeeId);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(m => m.Status == status);
        if (accountId.HasValue) query = query.Where(m => m.AccountId == accountId.Value);

        var rows = await query.OrderByDescending(m => m.PlannedAt ?? m.CreatedAt).Take(300).ToListAsync();
        var accountIds = rows.Select(r => r.AccountId).Distinct().ToList();
        var accountNames = await db.Accounts.AsNoTracking()
            .Where(a => accountIds.Contains(a.AccountId))
            .ToDictionaryAsync(a => a.AccountId, a => a.CompanyName);

        return rows.Select(m => MapMeeting(m, accountNames.GetValueOrDefault(m.AccountId, ""), names)).ToList();
    }

    public async Task<StaffingMeetingEditViewModel?> GetMeetingForEditAsync(int meetingId, int viewerEmployeeId, bool viewAll)
    {
        var m = await db.Meetings.AsNoTracking().FirstOrDefaultAsync(x => x.MeetingId == meetingId);
        if (m is null) return null;
        if (!await CanSeeAccountAsync(m.AccountId, viewerEmployeeId, viewAll)) return null;

        return new StaffingMeetingEditViewModel
        {
            MeetingId = m.MeetingId,
            AccountId = m.AccountId,
            ContactId = m.ContactId,
            PlannedAt = m.PlannedAt,
            ActualAt = m.ActualAt,
            VenueOrUrl = m.VenueOrUrl,
            Attendees = m.Attendees,
            Purpose = m.Purpose,
            Outcome = m.Outcome,
            ActionItems = m.ActionItems,
            FollowUpDate = m.FollowUpDate,
            Status = m.Status
        };
    }

    public async Task<StaffingSaveResult> SaveMeetingAsync(StaffingMeetingEditViewModel model, int actorEmployeeId, bool viewAll)
    {
        if (!await CanSeeAccountAsync(model.AccountId, actorEmployeeId, viewAll))
            return StaffingSaveResult.Fail("Account not found or access denied.");

        StaffingMeeting meeting;
        if (model.MeetingId == 0)
        {
            meeting = new StaffingMeeting
            {
                AccountId = model.AccountId,
                OwnerEmployeeId = actorEmployeeId,
                CreatedAt = DateTime.UtcNow,
                CreatedByEmployeeId = actorEmployeeId,
                Status = StaffingMeetingStatuses.Scheduled
            };
            db.Meetings.Add(meeting);
        }
        else
        {
            meeting = await db.Meetings.FirstAsync(m => m.MeetingId == model.MeetingId);
            if (!await CanSeeAccountAsync(meeting.AccountId, actorEmployeeId, viewAll))
                return StaffingSaveResult.Fail("Access denied.");
        }

        meeting.ContactId = model.ContactId;
        meeting.PlannedAt = model.PlannedAt;
        meeting.VenueOrUrl = model.VenueOrUrl?.Trim();
        meeting.Attendees = model.Attendees?.Trim();
        meeting.Purpose = model.Purpose.Trim();
        meeting.FollowUpDate = model.FollowUpDate;

        // Completing a meeting requires an outcome — scheduled meetings must not count as completed
        if (!string.IsNullOrWhiteSpace(model.Outcome))
        {
            meeting.Outcome = model.Outcome.Trim();
            meeting.ActionItems = model.ActionItems?.Trim();
            meeting.ActualAt = model.ActualAt ?? DateTime.Now;
            meeting.Status = StaffingMeetingStatuses.Completed;
        }
        else if (model.MeetingId == 0)
        {
            meeting.Status = StaffingMeetingStatuses.Scheduled;
        }

        var account = await db.Accounts.FirstAsync(a => a.AccountId == model.AccountId);
        account.UpdatedAt = DateTime.UtcNow;

        if (meeting.FollowUpDate.HasValue && !string.IsNullOrWhiteSpace(meeting.ActionItems))
        {
            db.Tasks.Add(new StaffingTask
            {
                AccountId = model.AccountId,
                OwnerEmployeeId = actorEmployeeId,
                Title = meeting.ActionItems.Trim(),
                DueDate = meeting.FollowUpDate.Value,
                Status = StaffingTaskStatuses.Open,
                Priority = StaffingTaskPriorities.Normal,
                ReminderEnabled = true,
                CreatedAt = DateTime.UtcNow,
                CreatedByEmployeeId = actorEmployeeId
            });
        }

        await db.SaveChangesAsync();
        return StaffingSaveResult.Success(
            meeting.Status == StaffingMeetingStatuses.Completed ? "Meeting completed." : "Meeting saved.",
            meeting.MeetingId);
    }

    public async Task<StaffingSaveResult> CompleteMeetingAsync(
        int meetingId, string outcome, string? actionItems, DateOnly? followUp, int actorEmployeeId, bool viewAll)
    {
        if (string.IsNullOrWhiteSpace(outcome))
            return StaffingSaveResult.Fail("Outcome is required to complete a meeting.");

        var meeting = await db.Meetings.FirstOrDefaultAsync(m => m.MeetingId == meetingId);
        if (meeting is null) return StaffingSaveResult.Fail("Meeting not found.");
        if (!await CanSeeAccountAsync(meeting.AccountId, actorEmployeeId, viewAll))
            return StaffingSaveResult.Fail("Access denied.");

        meeting.Outcome = outcome.Trim();
        meeting.ActionItems = actionItems?.Trim();
        meeting.FollowUpDate = followUp;
        meeting.ActualAt ??= DateTime.Now;
        meeting.Status = StaffingMeetingStatuses.Completed;

        if (followUp.HasValue && !string.IsNullOrWhiteSpace(actionItems))
        {
            db.Tasks.Add(new StaffingTask
            {
                AccountId = meeting.AccountId,
                OwnerEmployeeId = actorEmployeeId,
                Title = actionItems.Trim(),
                DueDate = followUp.Value,
                Status = StaffingTaskStatuses.Open,
                Priority = StaffingTaskPriorities.Normal,
                ReminderEnabled = true,
                CreatedAt = DateTime.UtcNow,
                CreatedByEmployeeId = actorEmployeeId
            });
        }

        await db.SaveChangesAsync();
        return StaffingSaveResult.Success("Meeting marked completed.", meeting.MeetingId);
    }

    // ----- Tasks -----

    public async Task BindTaskLookupsAsync(StaffingTaskEditViewModel model, int viewerEmployeeId, bool viewAll)
    {
        var accounts = await GetAccountsAsync(viewerEmployeeId, viewAll, null, null, null, null);
        model.AccountOptions = accounts.Select(a => new SelectListItem(a.CompanyName, a.AccountId.ToString(), a.AccountId == model.AccountId)).ToList();
        model.PriorityOptions = StaffingTaskPriorities.All
            .Select(p => new SelectListItem(p, p, p == model.Priority)).ToList();
        if (model.OwnerEmployeeId == 0) model.OwnerEmployeeId = viewerEmployeeId;
        model.AccountName = accounts.FirstOrDefault(a => a.AccountId == model.AccountId)?.CompanyName;
    }

    public async Task<IReadOnlyList<StaffingTaskListItem>> GetTasksAsync(
        int viewerEmployeeId, bool viewAll, bool overdueOnly, int? accountId)
    {
        var names = await GetEmployeeNameMapAsync();
        var today = DateOnly.FromDateTime(DateTime.Today);
        var query = db.Tasks.AsNoTracking().AsQueryable();

        if (!viewAll) query = query.Where(t => t.OwnerEmployeeId == viewerEmployeeId);
        if (accountId.HasValue) query = query.Where(t => t.AccountId == accountId.Value);
        if (overdueOnly)
            query = query.Where(t => t.Status == StaffingTaskStatuses.Open && t.DueDate < today);

        var rows = await query.OrderBy(t => t.DueDate).Take(300).ToListAsync();
        var accountIds = rows.Select(r => r.AccountId).Distinct().ToList();
        var accountNames = await db.Accounts.AsNoTracking()
            .Where(a => accountIds.Contains(a.AccountId))
            .ToDictionaryAsync(a => a.AccountId, a => a.CompanyName);

        return rows.Select(t => MapTask(t, accountNames.GetValueOrDefault(t.AccountId, ""), names)).ToList();
    }

    public async Task<StaffingSaveResult> SaveTaskAsync(StaffingTaskEditViewModel model, int actorEmployeeId, bool viewAll)
    {
        if (!await CanSeeAccountAsync(model.AccountId, actorEmployeeId, viewAll))
            return StaffingSaveResult.Fail("Account not found or access denied.");

        StaffingTask task;
        if (model.TaskId == 0)
        {
            task = new StaffingTask
            {
                AccountId = model.AccountId,
                CreatedAt = DateTime.UtcNow,
                CreatedByEmployeeId = actorEmployeeId
            };
            db.Tasks.Add(task);
        }
        else
        {
            task = await db.Tasks.FirstAsync(t => t.TaskId == model.TaskId);
        }

        task.Title = model.Title.Trim();
        task.Details = model.Details?.Trim();
        task.DueDate = model.DueDate;
        task.Priority = model.Priority;
        task.ReminderEnabled = model.ReminderEnabled;
        task.OwnerEmployeeId = model.OwnerEmployeeId > 0 ? model.OwnerEmployeeId : actorEmployeeId;
        task.Status = model.Status;

        await db.SaveChangesAsync();
        return StaffingSaveResult.Success("Follow-up saved.", task.TaskId);
    }

    public async Task<StaffingSaveResult> CompleteTaskAsync(int taskId, int actorEmployeeId, bool viewAll)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.TaskId == taskId);
        if (task is null) return StaffingSaveResult.Fail("Task not found.");
        if (!await CanSeeAccountAsync(task.AccountId, actorEmployeeId, viewAll))
            return StaffingSaveResult.Fail("Access denied.");

        task.Status = StaffingTaskStatuses.Done;
        task.CompletedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return StaffingSaveResult.Success("Follow-up marked done.");
    }

    // ----- Onboarding -----

    public async Task<VendorOnboardingEditViewModel?> GetOnboardingAsync(int accountId, int viewerEmployeeId, bool viewAll)
    {
        if (!await CanSeeAccountAsync(accountId, viewerEmployeeId, viewAll)) return null;
        var account = await db.Accounts.AsNoTracking().FirstAsync(a => a.AccountId == accountId);
        var row = await db.Onboardings.AsNoTracking()
            .Where(o => o.AccountId == accountId)
            .OrderByDescending(o => o.UpdatedAt)
            .FirstOrDefaultAsync();

        if (row is null)
        {
            var blank = new VendorOnboardingEditViewModel { AccountId = accountId, AccountName = account.CompanyName };
            blank.StageOptions = VendorOnboardingStages.All
                .Select(s => new SelectListItem(VendorOnboardingStages.DisplayName(s), s)).ToList();
            blank.VendorKindOptions = new List<SelectListItem>
            {
                new(StaffingAccountTypes.DisplayName(StaffingAccountTypes.DirectClient), StaffingAccountTypes.DirectClient),
                new(StaffingAccountTypes.DisplayName(StaffingAccountTypes.MasterVendor), StaffingAccountTypes.MasterVendor, true)
            };
            return blank;
        }

        return MapOnboarding(row, account.CompanyName);
    }

    public async Task<StaffingSaveResult> SaveOnboardingAsync(VendorOnboardingEditViewModel model, int actorEmployeeId, bool viewAll)
    {
        if (!await CanSeeAccountAsync(model.AccountId, actorEmployeeId, viewAll))
            return StaffingSaveResult.Fail("Account not found or access denied.");

        VendorOnboarding row;
        if (model.OnboardingId == 0)
        {
            row = new VendorOnboarding
            {
                AccountId = model.AccountId,
                CreatedAt = DateTime.UtcNow,
                CreatedByEmployeeId = actorEmployeeId
            };
            db.Onboardings.Add(row);
        }
        else
        {
            row = await db.Onboardings.FirstAsync(o => o.OnboardingId == model.OnboardingId);
        }

        var oldStage = row.Stage;
        row.VendorKind = model.VendorKind;
        row.Stage = model.Stage;
        row.PortalUrl = model.PortalUrl?.Trim();
        row.SubmissionDate = model.SubmissionDate;
        row.DecisionMaker = model.DecisionMaker?.Trim();
        row.ReferenceNumber = model.ReferenceNumber?.Trim();
        row.ApprovalDate = model.ApprovalDate;
        row.RenewalDate = model.RenewalDate;
        row.CommercialModel = model.CommercialModel?.Trim();
        row.PaymentTerms = model.PaymentTerms?.Trim();
        row.ContractValidity = model.ContractValidity?.Trim();
        row.SubVendorRestrictions = model.SubVendorRestrictions?.Trim();
        row.ChecklistNotes = model.ChecklistNotes?.Trim();
        row.UpdatedAt = DateTime.UtcNow;

        if (!string.Equals(oldStage, model.Stage, StringComparison.Ordinal) && model.OnboardingId > 0)
        {
            await AddAuditAsync(actorEmployeeId, "OnboardingStage", "Onboarding", row.OnboardingId, model.AccountId, oldStage, model.Stage);
        }

        await db.SaveChangesAsync();
        return StaffingSaveResult.Success("Onboarding saved.", row.OnboardingId);
    }

    // ----- Documents -----

    public async Task<StaffingSaveResult> AddDocumentAsync(StaffingDocumentUploadViewModel model, int actorEmployeeId, bool viewAll)
    {
        if (!await CanSeeAccountAsync(model.AccountId, actorEmployeeId, viewAll))
            return StaffingSaveResult.Fail("Account not found or access denied.");
        if (model.File is null || model.File.Length == 0)
            return StaffingSaveResult.Fail("Choose a file to upload.");

        var dir = Path.Combine(env.WebRootPath, UploadSubPath, model.AccountId.ToString());
        Directory.CreateDirectory(dir);

        var safeOriginal = Path.GetFileName(model.File.FileName);
        var stored = $"{DateTime.UtcNow:yyyyMMddHHmmss}_{Random.Shared.Next(1000, 9999)}_{safeOriginal}";
        var path = Path.Combine(dir, stored);
        await using (var stream = File.Create(path))
            await model.File.CopyToAsync(stream);

        var doc = new StaffingDocument
        {
            AccountId = model.AccountId,
            OnboardingId = model.OnboardingId,
            DocumentType = model.DocumentType.Trim(),
            OriginalFileName = safeOriginal,
            StoredFileName = stored,
            FileSizeBytes = model.File.Length,
            UploadedByEmployeeId = actorEmployeeId,
            UploadedAt = DateTime.UtcNow,
            Notes = model.Notes?.Trim()
        };
        db.Documents.Add(doc);
        await db.SaveChangesAsync();
        return StaffingSaveResult.Success("Document uploaded.", doc.DocumentId);
    }

    public async Task<(Stream? Stream, string? FileName, string? ContentType)> OpenDocumentAsync(
        int documentId, int viewerEmployeeId, bool viewAll)
    {
        var doc = await db.Documents.AsNoTracking().FirstOrDefaultAsync(d => d.DocumentId == documentId);
        if (doc is null) return (null, null, null);
        if (!await CanSeeAccountAsync(doc.AccountId, viewerEmployeeId, viewAll))
            return (null, null, null);

        var path = Path.Combine(env.WebRootPath, UploadSubPath, doc.AccountId.ToString(), doc.StoredFileName);
        if (!File.Exists(path)) return (null, null, null);

        Stream stream = File.OpenRead(path);
        return (stream, doc.OriginalFileName, "application/octet-stream");
    }

    // ----- Owner dashboard -----

    public async Task<OwnerDashboardViewModel> GetOwnerDashboardAsync(
        DateOnly from, DateOnly to, int? bdmId, string? accountType, string? stage)
    {
        var start = from.ToDateTime(TimeOnly.MinValue);
        var end = to.ToDateTime(TimeOnly.MaxValue);
        var today = DateOnly.FromDateTime(DateTime.Today);

        var accounts = db.Accounts.AsNoTracking().AsQueryable();
        if (bdmId.HasValue) accounts = accounts.Where(a => a.AssignedBdmEmployeeId == bdmId.Value);
        if (!string.IsNullOrWhiteSpace(accountType)) accounts = accounts.Where(a => a.AccountType == accountType);
        if (!string.IsNullOrWhiteSpace(stage)) accounts = accounts.Where(a => a.PipelineStage == stage);

        var accountList = await accounts.ToListAsync();
        var accountIds = accountList.Select(a => a.AccountId).ToList();

        var companiesApproached = accountList.Count(a => a.CreatedAt >= start && a.CreatedAt <= end);

        var meetingsQuery = db.Meetings.AsNoTracking()
            .Where(m => m.Status == StaffingMeetingStatuses.Completed
                        && m.ActualAt != null
                        && m.ActualAt >= start && m.ActualAt <= end
                        && !string.IsNullOrEmpty(m.Outcome));
        if (bdmId.HasValue) meetingsQuery = meetingsQuery.Where(m => m.OwnerEmployeeId == bdmId.Value);
        if (accountIds.Count > 0 && (accountType != null || stage != null))
            meetingsQuery = meetingsQuery.Where(m => accountIds.Contains(m.AccountId));
        var meetingsCompleted = await meetingsQuery.CountAsync();

        var approvalsQuery = db.Onboardings.AsNoTracking()
            .Where(o => o.Stage == VendorOnboardingStages.Approved
                        && o.ApprovalDate != null
                        && o.ApprovalDate >= from && o.ApprovalDate <= to);
        if (accountIds.Count > 0 && (bdmId.HasValue || accountType != null || stage != null))
            approvalsQuery = approvalsQuery.Where(o => accountIds.Contains(o.AccountId));
        var vendorApprovals = await approvalsQuery.CountAsync();

        // Phase 1: job requirements not built yet — show accounts at RequirementsReceived stage
        var openRequirements = accountList.Count(a => a.PipelineStage == StaffingPipelineStages.RequirementsReceived);

        var overdueQuery = db.Tasks.AsNoTracking()
            .Where(t => t.Status == StaffingTaskStatuses.Open && t.DueDate < today);
        if (bdmId.HasValue) overdueQuery = overdueQuery.Where(t => t.OwnerEmployeeId == bdmId.Value);
        var overdue = await overdueQuery.CountAsync();

        var funnelStages = new[]
        {
            StaffingPipelineStages.Contacted,
            StaffingPipelineStages.MeetingScheduled,
            StaffingPipelineStages.VendorOnboarding,
            StaffingPipelineStages.ApprovedVendor,
            StaffingPipelineStages.RequirementsReceived
        };
        var funnel = funnelStages.Select(s => new FunnelStageCount
        {
            Stage = s,
            Label = StaffingPipelineStages.DisplayName(s),
            Count = accountList.Count(a => a.PipelineStage == s)
        }).ToList();

        // Also count "Meetings completed" style stages from meeting data for contacted bar context
        var alerts = new List<string>();
        if (overdue > 0) alerts.Add($"{overdue} overdue follow-up(s).");

        var staleDays = 14;
        var staleCutoff = DateTime.UtcNow.AddDays(-staleDays);
        var stale = accountList.Count(a => a.UpdatedAt < staleCutoff && a.Status == StaffingAccountStatuses.Active);
        if (stale > 0) alerts.Add($"{stale} active account(s) with no update for {staleDays}+ days.");

        var pendingOnboarding = await db.Onboardings.AsNoTracking()
            .CountAsync(o => o.Stage != VendorOnboardingStages.Approved
                             && o.Stage != VendorOnboardingStages.Rejected
                             && o.Stage != VendorOnboardingStages.NotStarted);
        if (pendingOnboarding > 0) alerts.Add($"{pendingOnboarding} vendor onboarding(s) in progress.");

        var bdmOptions = await attendanceDb.Employees.AsNoTracking()
            .Include(e => e.Role)
            .Where(e => e.IsActive && (
                e.Role!.Code == AttendanceRoles.StaffingBdm ||
                e.Role.Code == AttendanceRoles.StaffingBdManager ||
                e.Role.Code == AttendanceRoles.SystemAdministrator))
            .OrderBy(e => e.FirstName)
            .Select(e => new SelectListItem(e.FirstName + " " + (e.LastName ?? ""), e.EmployeeId.ToString(), e.EmployeeId == bdmId))
            .ToListAsync();
        bdmOptions.Insert(0, new SelectListItem("All BDMs", "", !bdmId.HasValue));

        return new OwnerDashboardViewModel
        {
            FromDate = from,
            ToDate = to,
            BdmEmployeeId = bdmId,
            AccountType = accountType,
            PipelineStage = stage,
            CompaniesApproached = companiesApproached,
            ClientMeetingsCompleted = meetingsCompleted,
            VendorApprovals = vendorApprovals,
            OpenRequirements = openRequirements,
            OverdueFollowUps = overdue,
            Funnel = funnel,
            Alerts = alerts,
            BdmOptions = bdmOptions,
            AccountTypeOptions = StaffingAccountTypes.All
                .Select(t => new SelectListItem(StaffingAccountTypes.DisplayName(t), t, t == accountType)).ToList(),
            StageOptions = StaffingPipelineStages.All
                .Select(s => new SelectListItem(StaffingPipelineStages.DisplayName(s), s, s == stage)).ToList()
        };
    }

    public async Task<IReadOnlyList<StaffingMeetingListItem>> GetCompletedMeetingsForDashboardAsync(
        DateOnly from, DateOnly to, int? bdmId)
    {
        var start = from.ToDateTime(TimeOnly.MinValue);
        var end = to.ToDateTime(TimeOnly.MaxValue);
        var names = await GetEmployeeNameMapAsync();
        var query = db.Meetings.AsNoTracking()
            .Where(m => m.Status == StaffingMeetingStatuses.Completed
                        && m.ActualAt != null
                        && m.ActualAt >= start && m.ActualAt <= end
                        && m.Outcome != null && m.Outcome != "");
        if (bdmId.HasValue)
            query = query.Where(m => m.OwnerEmployeeId == bdmId.Value);

        var rows = await query.OrderByDescending(m => m.ActualAt).Take(300).ToListAsync();
        var accountIds = rows.Select(r => r.AccountId).Distinct().ToList();
        var accountNames = await db.Accounts.AsNoTracking()
            .Where(a => accountIds.Contains(a.AccountId))
            .ToDictionaryAsync(a => a.AccountId, a => a.CompanyName);

        return rows.Select(m => MapMeeting(m, accountNames.GetValueOrDefault(m.AccountId, ""), names)).ToList();
    }

    public async Task<IReadOnlyList<StaffingAccountListItem>> GetAccountsForDashboardAsync(
        DateOnly from, DateOnly to, int? bdmId, string? accountType)
    {
        var list = await GetAccountsAsync(0, true, null, null, accountType, bdmId);
        var start = from.ToDateTime(TimeOnly.MinValue);
        var end = to.ToDateTime(TimeOnly.MaxValue);
        // Re-query created in range
        var ids = await db.Accounts.AsNoTracking()
            .Where(a => a.CreatedAt >= start && a.CreatedAt <= end
                        && (bdmId == null || a.AssignedBdmEmployeeId == bdmId)
                        && (accountType == null || a.AccountType == accountType))
            .Select(a => a.AccountId)
            .ToListAsync();
        return list.Where(a => ids.Contains(a.AccountId)).ToList();
    }

    // ----- Reports -----

    public async Task<IReadOnlyList<StaffingReportRow>> GetDailyActivityReportAsync(
        DateOnly day, int? bdmId, int viewerEmployeeId, bool viewAll)
    {
        var acts = await GetActivitiesAsync(viewerEmployeeId, viewAll, day, day, null);
        if (bdmId.HasValue && viewAll)
        {
            var names = await GetEmployeeNameMapAsync();
            var name = names.GetValueOrDefault(bdmId.Value, "");
            acts = acts.Where(a => a.OwnerName == name).ToList();
        }

        return acts.Select(a => new StaffingReportRow
        {
            Column1 = a.ActivityAt.ToString("yyyy-MM-dd HH:mm"),
            Column2 = a.AccountName,
            Column3 = a.ActivityTypeLabel,
            Column4 = a.Summary,
            Column5 = a.Outcome ?? "",
            Column6 = a.OwnerName + (a.IsSelfReported ? " (self-reported)" : "")
        }).ToList();
    }

    public async Task<IReadOnlyList<StaffingReportRow>> GetOverdueTasksReportAsync(
        int? bdmId, int viewerEmployeeId, bool viewAll)
    {
        var tasks = await GetTasksAsync(viewerEmployeeId, viewAll, overdueOnly: true, null);
        if (bdmId.HasValue && viewAll)
            tasks = tasks.Where(t => true).ToList(); // already scoped by owner when !viewAll

        return tasks.Select(t => new StaffingReportRow
        {
            Column1 = t.DueDate.ToString("yyyy-MM-dd"),
            Column2 = t.AccountName,
            Column3 = t.Title,
            Column4 = t.Priority,
            Column5 = t.OwnerName,
            Column6 = t.Status
        }).ToList();
    }

    public async Task<IReadOnlyList<StaffingReportRow>> GetOnboardingStatusReportAsync(int viewerEmployeeId, bool viewAll)
    {
        var names = await GetEmployeeNameMapAsync();
        var query = db.Onboardings.AsNoTracking().AsQueryable();
        if (!viewAll)
        {
            var myAccounts = await db.Accounts.AsNoTracking()
                .Where(a => a.AssignedBdmEmployeeId == viewerEmployeeId)
                .Select(a => a.AccountId).ToListAsync();
            query = query.Where(o => myAccounts.Contains(o.AccountId));
        }

        var rows = await query.OrderBy(o => o.Stage).ToListAsync();
        var accountIds = rows.Select(r => r.AccountId).Distinct().ToList();
        var accountNames = await db.Accounts.AsNoTracking()
            .Where(a => accountIds.Contains(a.AccountId))
            .ToDictionaryAsync(a => a.AccountId, a => a.CompanyName);

        return rows.Select(o => new StaffingReportRow
        {
            Column1 = accountNames.GetValueOrDefault(o.AccountId, ""),
            Column2 = VendorOnboardingStages.DisplayName(o.Stage),
            Column3 = o.ReferenceNumber ?? "",
            Column4 = o.SubmissionDate?.ToString("yyyy-MM-dd") ?? "",
            Column5 = o.ApprovalDate?.ToString("yyyy-MM-dd") ?? "",
            Column6 = o.RenewalDate?.ToString("yyyy-MM-dd") ?? ""
        }).ToList();
    }

    public async Task<IReadOnlyList<StaffingReportRow>> GetFunnelReportAsync(DateOnly from, DateOnly to, int? bdmId)
    {
        var dash = await GetOwnerDashboardAsync(from, to, bdmId, null, null);
        return dash.Funnel.Select(f => new StaffingReportRow
        {
            Column1 = f.Label,
            Column2 = f.Count.ToString(),
            Column3 = "",
            Column4 = "",
            Column5 = "",
            Column6 = ""
        }).ToList();
    }

    // ----- helpers -----

    private async Task AddAuditAsync(
        int actorId, string action, string entityType, int? entityId, int? accountId, string? prev, string? next)
    {
        db.AuditEvents.Add(new StaffingAuditEvent
        {
            ActorEmployeeId = actorId,
            OccurredAt = DateTime.UtcNow,
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            AccountId = accountId,
            PreviousValues = prev,
            NewValues = next
        });
        await Task.CompletedTask;
    }

    private static StaffingMeetingListItem MapMeeting(StaffingMeeting m, string accountName, Dictionary<int, string> names) =>
        new()
        {
            MeetingId = m.MeetingId,
            AccountId = m.AccountId,
            AccountName = accountName,
            PlannedAt = m.PlannedAt,
            ActualAt = m.ActualAt,
            Purpose = m.Purpose,
            Status = m.Status,
            Outcome = m.Outcome,
            OwnerName = names.GetValueOrDefault(m.OwnerEmployeeId, "")
        };

    private static StaffingTaskListItem MapTask(StaffingTask t, string accountName, Dictionary<int, string> names)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return new StaffingTaskListItem
        {
            TaskId = t.TaskId,
            AccountId = t.AccountId,
            AccountName = accountName,
            Title = t.Title,
            DueDate = t.DueDate,
            Status = t.Status,
            Priority = t.Priority,
            OwnerName = names.GetValueOrDefault(t.OwnerEmployeeId, ""),
            IsOverdue = t.Status == StaffingTaskStatuses.Open && t.DueDate < today
        };
    }

    private static VendorOnboardingEditViewModel MapOnboarding(VendorOnboarding o, string accountName)
    {
        var vm = new VendorOnboardingEditViewModel
        {
            OnboardingId = o.OnboardingId,
            AccountId = o.AccountId,
            VendorKind = o.VendorKind,
            Stage = o.Stage,
            PortalUrl = o.PortalUrl,
            SubmissionDate = o.SubmissionDate,
            DecisionMaker = o.DecisionMaker,
            ReferenceNumber = o.ReferenceNumber,
            ApprovalDate = o.ApprovalDate,
            RenewalDate = o.RenewalDate,
            CommercialModel = o.CommercialModel,
            PaymentTerms = o.PaymentTerms,
            ContractValidity = o.ContractValidity,
            SubVendorRestrictions = o.SubVendorRestrictions,
            ChecklistNotes = o.ChecklistNotes,
            AccountName = accountName,
            StageOptions = VendorOnboardingStages.All
                .Select(s => new SelectListItem(VendorOnboardingStages.DisplayName(s), s, s == o.Stage)).ToList(),
            VendorKindOptions =
            [
                new SelectListItem(StaffingAccountTypes.DisplayName(StaffingAccountTypes.DirectClient), StaffingAccountTypes.DirectClient, o.VendorKind == StaffingAccountTypes.DirectClient),
                new SelectListItem(StaffingAccountTypes.DisplayName(StaffingAccountTypes.MasterVendor), StaffingAccountTypes.MasterVendor, o.VendorKind == StaffingAccountTypes.MasterVendor)
            ]
        };
        return vm;
    }
}
