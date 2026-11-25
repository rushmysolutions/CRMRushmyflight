using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RushMyBookings.Crm.Entities.Staffing;
using RushMyBookings.Crm.Helpers;
using RushMyBookings.Crm.Services;
using RushMyBookings.Crm.ViewModels.Staffing;

namespace RushMyBookings.Crm.Controllers;

/// <summary>
/// IT Staffing module — Internal portal only.
/// Login stays the same (CRM / Internal); this is just another Internal nav group.
/// </summary>
[Authorize]
public class StaffingController(IStaffingService staffing) : Controller
{
    private bool EnsureStaffing() => StaffingAccess.CanAccessStaffing(User);

    private int? EmployeeId => AttendanceAccess.GetEmployeeId(User);

    private bool ViewAll => StaffingAccess.CanViewAllAccounts(User);

    // ----- Owner dashboard (SystemAdministrator only) -----

    [HttpGet]
    public async Task<IActionResult> Dashboard(DateOnly? from, DateOnly? to, int? bdmId, string? accountType, string? stage)
    {
        if (!EnsureStaffing() || !StaffingAccess.CanViewOwnerDashboard(User))
            return Forbid();

        var today = DateOnly.FromDateTime(DateTime.Today);
        var fromDate = from ?? new DateOnly(today.Year, today.Month, 1);
        var toDate = to ?? today;

        ViewData["Title"] = "IT Staffing — Owner Dashboard";
        ViewData["ActiveNav"] = "staffing-dashboard";
        return View(await staffing.GetOwnerDashboardAsync(fromDate, toDate, bdmId, accountType, stage));
    }

    [HttpGet]
    public async Task<IActionResult> DashboardMeetings(DateOnly? from, DateOnly? to, int? bdmId)
    {
        if (!EnsureStaffing() || !StaffingAccess.CanViewOwnerDashboard(User))
            return Forbid();

        var today = DateOnly.FromDateTime(DateTime.Today);
        ViewData["Title"] = "Completed meetings";
        ViewData["ActiveNav"] = "staffing-dashboard";
        return View("MeetingList", await staffing.GetCompletedMeetingsForDashboardAsync(
            from ?? new DateOnly(today.Year, today.Month, 1), to ?? today, bdmId));
    }

    // ----- Companies -----

    [HttpGet]
    public async Task<IActionResult> Companies(string? q, string? stage, string? accountType, int? bdmId)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        ViewData["Title"] = "Companies";
        ViewData["ActiveNav"] = "staffing-companies";
        ViewBag.Q = q;
        ViewBag.Stage = stage;
        ViewBag.AccountType = accountType;

        return View(await staffing.GetAccountsAsync(EmployeeId.Value, ViewAll, q, stage, accountType, bdmId));
    }

    [HttpGet]
    public async Task<IActionResult> CreateCompany()
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        var model = new StaffingAccountEditViewModel();
        await staffing.BindAccountLookupsAsync(model, EmployeeId.Value, StaffingAccess.CanViewOwnerDashboard(User));
        ViewData["Title"] = "Add company";
        ViewData["ActiveNav"] = "staffing-companies";
        return View("EditCompany", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCompany(StaffingAccountEditViewModel model)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        await staffing.BindAccountLookupsAsync(model, EmployeeId.Value, StaffingAccess.CanViewOwnerDashboard(User));

        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Add company";
            ViewData["ActiveNav"] = "staffing-companies";
            return View("EditCompany", model);
        }

        var result = await staffing.CreateAccountAsync(model, EmployeeId.Value);
        if (!result.Ok)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            ViewData["Title"] = "Add company";
            ViewData["ActiveNav"] = "staffing-companies";
            return View("EditCompany", model);
        }

        TempData["StaffingSuccess"] = result.Message;
        if (!string.IsNullOrEmpty(result.Warning))
            TempData["StaffingWarning"] = result.Warning;

        return RedirectToAction(nameof(Company), new { id = result.Id });
    }

    [HttpGet]
    public async Task<IActionResult> EditCompany(int id)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        var model = await staffing.GetAccountForEditAsync(id, EmployeeId.Value, ViewAll);
        if (model is null) return NotFound();

        await staffing.BindAccountLookupsAsync(model, EmployeeId.Value, StaffingAccess.CanViewOwnerDashboard(User));
        ViewData["Title"] = "Edit company";
        ViewData["ActiveNav"] = "staffing-companies";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCompany(StaffingAccountEditViewModel model)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        await staffing.BindAccountLookupsAsync(model, EmployeeId.Value, StaffingAccess.CanViewOwnerDashboard(User));

        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Edit company";
            ViewData["ActiveNav"] = "staffing-companies";
            return View(model);
        }

        var result = await staffing.UpdateAccountAsync(model, EmployeeId.Value, ViewAll);
        if (!result.Ok)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            ViewData["Title"] = "Edit company";
            ViewData["ActiveNav"] = "staffing-companies";
            return View(model);
        }

        TempData["StaffingSuccess"] = result.Message;
        if (!string.IsNullOrEmpty(result.Warning))
            TempData["StaffingWarning"] = result.Warning;
        return RedirectToAction(nameof(Company), new { id = model.AccountId });
    }

    [HttpGet]
    public async Task<IActionResult> Company(int id)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        var detail = await staffing.GetAccountDetailAsync(id, EmployeeId.Value, ViewAll);
        if (detail is null) return NotFound();

        ViewData["Title"] = detail.Account.CompanyName;
        ViewData["ActiveNav"] = "staffing-companies";
        return View(detail);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStage(ChangeStageViewModel model)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        var result = await staffing.ChangeStageAsync(model, EmployeeId.Value, ViewAll);
        TempData[result.Ok ? "StaffingSuccess" : "StaffingError"] = result.Message;
        return RedirectToAction(nameof(Company), new { id = model.AccountId });
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveContact(StaffingContactEditViewModel model)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        var result = await staffing.SaveContactAsync(model, EmployeeId.Value, ViewAll);
        TempData[result.Ok ? "StaffingSuccess" : "StaffingError"] = result.Message;
        if (!string.IsNullOrEmpty(result.Warning))
            TempData["StaffingWarning"] = result.Warning;
        return RedirectToAction(nameof(Company), new { id = model.AccountId });
    }

    // ----- Activities -----

    [HttpGet]
    public async Task<IActionResult> Activities(DateOnly? from, DateOnly? to, int? accountId)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        ViewData["Title"] = "Activities";
        ViewData["ActiveNav"] = "staffing-activities";
        ViewBag.From = from;
        ViewBag.To = to;
        return View(await staffing.GetActivitiesAsync(EmployeeId.Value, ViewAll, from, to, accountId));
    }

    [HttpGet]
    public async Task<IActionResult> LogActivity(int? accountId)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        var model = new StaffingActivityEditViewModel
        {
            AccountId = accountId ?? 0,
            ActivityAt = DateTime.Now
        };
        await staffing.BindActivityLookupsAsync(model, EmployeeId.Value, ViewAll);
        ViewData["Title"] = "Log activity";
        ViewData["ActiveNav"] = "staffing-activities";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LogActivity(StaffingActivityEditViewModel model)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        await staffing.BindActivityLookupsAsync(model, EmployeeId.Value, ViewAll);

        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Log activity";
            ViewData["ActiveNav"] = "staffing-activities";
            return View(model);
        }

        var result = await staffing.LogActivityAsync(model, EmployeeId.Value, ViewAll);
        if (!result.Ok)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            ViewData["Title"] = "Log activity";
            ViewData["ActiveNav"] = "staffing-activities";
            return View(model);
        }

        TempData["StaffingSuccess"] = result.Message;
        return RedirectToAction(nameof(Company), new { id = model.AccountId });
    }

    // ----- Meetings -----

    [HttpGet]
    public async Task<IActionResult> Meetings(string? status, int? accountId)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        ViewData["Title"] = "Meetings";
        ViewData["ActiveNav"] = "staffing-meetings";
        ViewBag.Status = status;
        return View(await staffing.GetMeetingsAsync(EmployeeId.Value, ViewAll, status, accountId));
    }

    [HttpGet]
    public async Task<IActionResult> ScheduleMeeting(int? accountId)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        var model = new StaffingMeetingEditViewModel
        {
            AccountId = accountId ?? 0,
            PlannedAt = DateTime.Now.AddHours(1)
        };
        await staffing.BindMeetingLookupsAsync(model, EmployeeId.Value, ViewAll);
        ViewData["Title"] = "Schedule meeting";
        ViewData["ActiveNav"] = "staffing-meetings";
        return View("EditMeeting", model);
    }

    [HttpGet]
    public async Task<IActionResult> EditMeeting(int id)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        var model = await staffing.GetMeetingForEditAsync(id, EmployeeId.Value, ViewAll);
        if (model is null) return NotFound();
        await staffing.BindMeetingLookupsAsync(model, EmployeeId.Value, ViewAll);
        ViewData["Title"] = "Edit meeting";
        ViewData["ActiveNav"] = "staffing-meetings";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveMeeting(StaffingMeetingEditViewModel model)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        await staffing.BindMeetingLookupsAsync(model, EmployeeId.Value, ViewAll);

        if (!ModelState.IsValid)
        {
            ViewData["Title"] = model.MeetingId == 0 ? "Schedule meeting" : "Edit meeting";
            ViewData["ActiveNav"] = "staffing-meetings";
            return View("EditMeeting", model);
        }

        var result = await staffing.SaveMeetingAsync(model, EmployeeId.Value, ViewAll);
        if (!result.Ok)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            ViewData["Title"] = "Meeting";
            ViewData["ActiveNav"] = "staffing-meetings";
            return View("EditMeeting", model);
        }

        TempData["StaffingSuccess"] = result.Message;
        return RedirectToAction(nameof(Company), new { id = model.AccountId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteMeeting(int meetingId, int accountId, string outcome, string? actionItems, DateOnly? followUpDate)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        var result = await staffing.CompleteMeetingAsync(meetingId, outcome, actionItems, followUpDate, EmployeeId.Value, ViewAll);
        TempData[result.Ok ? "StaffingSuccess" : "StaffingError"] = result.Message;
        return RedirectToAction(nameof(Company), new { id = accountId });
    }

    // ----- Tasks -----

    [HttpGet]
    public async Task<IActionResult> Tasks(bool overdueOnly = false, int? accountId = null)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        ViewData["Title"] = "Follow-ups";
        ViewData["ActiveNav"] = "staffing-tasks";
        ViewBag.OverdueOnly = overdueOnly;
        return View(await staffing.GetTasksAsync(EmployeeId.Value, ViewAll, overdueOnly, accountId));
    }

    [HttpGet]
    public async Task<IActionResult> CreateTask(int? accountId)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        var model = new StaffingTaskEditViewModel { AccountId = accountId ?? 0, OwnerEmployeeId = EmployeeId.Value };
        await staffing.BindTaskLookupsAsync(model, EmployeeId.Value, ViewAll);
        ViewData["Title"] = "Create follow-up";
        ViewData["ActiveNav"] = "staffing-tasks";
        return View("EditTask", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveTask(StaffingTaskEditViewModel model)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        await staffing.BindTaskLookupsAsync(model, EmployeeId.Value, ViewAll);

        if (!ModelState.IsValid)
        {
            ViewData["Title"] = "Follow-up";
            ViewData["ActiveNav"] = "staffing-tasks";
            return View("EditTask", model);
        }

        var result = await staffing.SaveTaskAsync(model, EmployeeId.Value, ViewAll);
        TempData[result.Ok ? "StaffingSuccess" : "StaffingError"] = result.Message;
        return RedirectToAction(nameof(Company), new { id = model.AccountId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteTask(int taskId, int accountId)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        var result = await staffing.CompleteTaskAsync(taskId, EmployeeId.Value, ViewAll);
        TempData[result.Ok ? "StaffingSuccess" : "StaffingError"] = result.Message;
        return RedirectToAction(nameof(Company), new { id = accountId });
    }

    // ----- Onboarding + documents -----

    [HttpGet]
    public async Task<IActionResult> Onboarding(int accountId)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        var model = await staffing.GetOnboardingAsync(accountId, EmployeeId.Value, ViewAll);
        if (model is null) return NotFound();
        ViewData["Title"] = "Vendor onboarding";
        ViewData["ActiveNav"] = "staffing-companies";
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveOnboarding(VendorOnboardingEditViewModel model)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        var result = await staffing.SaveOnboardingAsync(model, EmployeeId.Value, ViewAll);
        TempData[result.Ok ? "StaffingSuccess" : "StaffingError"] = result.Message;
        return RedirectToAction(nameof(Company), new { id = model.AccountId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadDocument(StaffingDocumentUploadViewModel model)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        var result = await staffing.AddDocumentAsync(model, EmployeeId.Value, ViewAll);
        TempData[result.Ok ? "StaffingSuccess" : "StaffingError"] = result.Message;
        return RedirectToAction(nameof(Company), new { id = model.AccountId });
    }

    [HttpGet]
    public async Task<IActionResult> DownloadDocument(int id)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        var (stream, fileName, contentType) = await staffing.OpenDocumentAsync(id, EmployeeId.Value, ViewAll);
        if (stream is null || fileName is null) return NotFound();
        return File(stream, contentType ?? "application/octet-stream", fileName);
    }

    // ----- Reports -----

    [HttpGet]
    public async Task<IActionResult> Reports(string? type, DateOnly? day, DateOnly? from, DateOnly? to, int? bdmId)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();
        type ??= "daily";
        var today = DateOnly.FromDateTime(DateTime.Today);
        day ??= today;
        from ??= new DateOnly(today.Year, today.Month, 1);
        to ??= today;

        IReadOnlyList<StaffingReportRow> rows = type switch
        {
            "overdue" => await staffing.GetOverdueTasksReportAsync(bdmId, EmployeeId.Value, ViewAll),
            "onboarding" => await staffing.GetOnboardingStatusReportAsync(EmployeeId.Value, ViewAll),
            "funnel" => StaffingAccess.CanViewOwnerDashboard(User)
                ? await staffing.GetFunnelReportAsync(from.Value, to.Value, bdmId)
                : [],
            _ => await staffing.GetDailyActivityReportAsync(day.Value, bdmId, EmployeeId.Value, ViewAll)
        };

        ViewData["Title"] = "Staffing reports";
        ViewData["ActiveNav"] = "staffing-reports";
        ViewBag.Type = type;
        ViewBag.Day = day;
        ViewBag.From = from;
        ViewBag.To = to;
        return View(rows);
    }

    [HttpGet]
    public async Task<IActionResult> ExportReport(string? type, DateOnly? day, DateOnly? from, DateOnly? to, int? bdmId)
    {
        if (!EnsureStaffing() || EmployeeId is null) return Forbid();

        type ??= "daily";
        var today = DateOnly.FromDateTime(DateTime.Today);
        day ??= today;
        from ??= new DateOnly(today.Year, today.Month, 1);
        to ??= today;

        IReadOnlyList<StaffingReportRow> rows = type switch
        {
            "overdue" => await staffing.GetOverdueTasksReportAsync(bdmId, EmployeeId.Value, ViewAll),
            "onboarding" => await staffing.GetOnboardingStatusReportAsync(EmployeeId.Value, ViewAll),
            "funnel" => StaffingAccess.CanViewOwnerDashboard(User)
                ? await staffing.GetFunnelReportAsync(from.Value, to.Value, bdmId)
                : [],
            _ => await staffing.GetDailyActivityReportAsync(day.Value, bdmId, EmployeeId.Value, ViewAll)
        };

        var headers = type switch
        {
            "overdue" => new[] { "Due", "Company", "Title", "Priority", "Owner", "Status" },
            "onboarding" => new[] { "Company", "Stage", "Ref", "Submitted", "Approved", "Renewal" },
            "funnel" => new[] { "Stage", "Count", "", "", "", "" },
            _ => new[] { "When", "Company", "Type", "Summary", "Outcome", "Owner" }
        };

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Report");
        for (var c = 0; c < headers.Length; c++)
            ws.Cell(1, c + 1).Value = headers[c];
        ws.Range(1, 1, 1, headers.Length).Style.Font.Bold = true;

        var r = 2;
        foreach (var row in rows)
        {
            ws.Cell(r, 1).Value = row.Column1;
            ws.Cell(r, 2).Value = row.Column2;
            ws.Cell(r, 3).Value = row.Column3;
            ws.Cell(r, 4).Value = row.Column4;
            ws.Cell(r, 5).Value = row.Column5;
            ws.Cell(r, 6).Value = row.Column6;
            r++;
        }

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return File(ms.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"staffing-{type}-{today:yyyyMMdd}.xlsx");
    }
}
