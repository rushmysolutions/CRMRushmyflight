using ClosedXML.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RushMyBookings.Crm.Entities.Attendance;
using RushMyBookings.Crm.Helpers;
using RushMyBookings.Crm.Services;
using RushMyBookings.Crm.ViewModels.Attendance;

namespace RushMyBookings.Crm.Controllers;

[Authorize]
public class AttendanceReportsController(IAttendanceService attendance) : Controller
{
    private IActionResult? RequireAttendanceEmployee()
    {
        if (!AttendanceAccess.HasAttendanceAccess(User))
        {
            return View("~/Views/Attendance/NoAccess.cshtml");
        }

        return null;
    }

    [HttpGet]
    public async Task<IActionResult> Team(DateOnly? date, int? teamId, string? q)
    {
        var denied = RequireAttendanceEmployee();
        if (denied is not null)
        {
            return denied;
        }

        if (!AttendanceAccess.CanViewTeam(User))
        {
            return Forbid();
        }

        var viewerId = AttendanceAccess.GetEmployeeId(User)!.Value;
        var canViewAll = AttendanceAccess.CanViewAll(User);
        var day = date ?? DateOnly.FromDateTime(DateTime.Today);

        var vm = new TeamAttendanceViewModel
        {
            Date = day,
            TeamId = teamId,
            Search = q?.Trim(),
            Teams = canViewAll ? await attendance.GetTeamsAsync() : [],
            Rows = await attendance.GetTeamAttendanceAsync(viewerId, teamId, day, canViewAll, q)
        };

        ViewData["Title"] = "Team Attendance";
        ViewData["ActiveNav"] = "attendance-team";
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Monthly(int? year, int? month, int? teamId, int? employeeId, string? q)
    {
        var denied = RequireAttendanceEmployee();
        if (denied is not null)
        {
            return denied;
        }

        var viewerId = AttendanceAccess.GetEmployeeId(User)!.Value;
        var viewerRole = AttendanceAccess.GetAttendanceRole(User);
        var canViewAll = AttendanceAccess.CanViewAll(User);
        var canViewTeam = AttendanceAccess.CanViewTeam(User);
        var (y, m) = AttendancePeriodHelper.Clamp(year, month);
        var Teams = canViewAll? await attendance.GetTeamsAsync(): [];

        // Employee without team/all rights can only see self
        if (!canViewAll && !canViewTeam)
        {
            employeeId = viewerId;
        }

        IReadOnlyList<EmployeeOption> employeeOptions = [];
        if (canViewAll || canViewTeam)
        {
            employeeOptions = await attendance.GetEmployeeFilterOptionsAsync(viewerRole);
        }

        var rows = await attendance.GetMonthlySummariesAsync(
            y, m, employeeId, viewerId, canViewAll, canViewTeam, viewerRole, teamId, q);

        var vm = new MonthlyReportViewModel
        {
            Year = y,
            Month = m,
            EmployeeId = employeeId,
            Search = q?.Trim(),
            Employees = employeeOptions,
            Rows = rows,
            Teams = Teams,
            DayNumbers = Enumerable.Range(1, DateTime.DaysInMonth(y, m)).ToList(),
            CanCloseMonth = AttendanceAccess.CanCloseMonth(User)
        };

        ViewBag.AllowedMonths = AttendancePeriodHelper.GetAllowedMonths();
        ViewData["Title"] = "Monthly Report";
        ViewData["ActiveNav"] = "attendance-reports";
        return View(vm);
    }



    [HttpGet]
    public async Task<IActionResult> ExportMonthlyExcel(int year, int month, int? teamId, string? q)
    {
        var denied = RequireAttendanceEmployee();
        if (denied is not null)
            return denied;

        var viewerId = AttendanceAccess.GetEmployeeId(User)!.Value;
        var viewerRole = AttendanceAccess.GetAttendanceRole(User);
        var canViewAll = AttendanceAccess.CanViewAll(User);
        var canViewTeam = AttendanceAccess.CanViewTeam(User);

        var (y, m) = AttendancePeriodHelper.Clamp(year, month);

        // Export all employees visible to the current user.
        // Do not pass employeeId, so the employee dropdown
        // does not restrict the Excel export to one employee.
        var rows = await attendance.GetMonthlySummariesAsync(
            y,
            m,
            null,
            viewerId,
            canViewAll,
            canViewTeam,
            viewerRole,
                teamId,
            null

        );

        using var workbook = new XLWorkbook();

        // =========================================
        // SHEET 1: MONTHLY SUMMARY
        // =========================================
        var summary = workbook.Worksheets.Add("Monthly Summary");

        string[] headers =
        {
        "Employee Code",
        "Employee Name",
        "Team",
        "Working Days",
        "Present",
        "Absent",
        "Half Day",
        "Leave",
        "WFH",
        "Week Off",
        "Holidays",
        "Total Hours",
        "Attendance %",
        "Status"
    };

        for (int i = 0; i < headers.Length; i++)
            summary.Cell(1, i + 1).Value = headers[i];

        var header = summary.Range(1, 1, 1, headers.Length);
        header.Style.Font.Bold = true;
        header.Style.Fill.BackgroundColor = XLColor.DarkBlue;
        header.Style.Font.FontColor = XLColor.White;
        header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        int rowNo = 2;

        foreach (var emp in rows)
        {
            var weekOffs = emp.Days.Count(d => d.IsWeekend);
            var holidays = emp.Days.Count(d => d.IsHoliday);

            summary.Cell(rowNo, 1).Value = emp.EmpCode;
            summary.Cell(rowNo, 2).Value = emp.FullName;
            summary.Cell(rowNo, 3).Value = emp.TeamName ?? "-";
            summary.Cell(rowNo, 4).Value = emp.WorkingDaysInMonth;
            summary.Cell(rowNo, 5).Value = emp.PresentDays;
            summary.Cell(rowNo, 6).Value = emp.AbsentDays;
            summary.Cell(rowNo, 7).Value = emp.HalfDays;
            summary.Cell(rowNo, 8).Value = emp.LeaveDays;
            summary.Cell(rowNo, 9).Value = emp.WfhDays;
            summary.Cell(rowNo, 10).Value = weekOffs;
            summary.Cell(rowNo, 11).Value = holidays;
            summary.Cell(rowNo, 12).Value = emp.WorkHoursDisplay;
            summary.Cell(rowNo, 13).Value = emp.AttendancePercent;
            summary.Cell(rowNo, 14).Value = emp.Status.ToString();

            rowNo++;
        }

        summary.Column(13).Style.NumberFormat.Format = "0.00";
        summary.Columns().AdjustToContents();
        summary.SheetView.FreezeRows(1);
        summary.RangeUsed()?.SetAutoFilter();

        // =========================================
        // SHEET 2: DAILY ATTENDANCE
        // =========================================
        var daily = workbook.Worksheets.Add("Daily Attendance");

        daily.Cell(1, 1).Value = "Employee Code";
        daily.Cell(1, 2).Value = "Employee Name";
        daily.Cell(1, 3).Value = "Team";

        int daysInMonth = DateTime.DaysInMonth(y, m);

        for (int day = 1; day <= daysInMonth; day++)
        {
            var date = new DateOnly(y, m, day);
            daily.Cell(1, day + 3).Value =
                date.ToString("dd MMM (ddd)");
        }

        var dailyHeader = daily.Range(1, 1, 1, daysInMonth + 3);
        dailyHeader.Style.Font.Bold = true;
        dailyHeader.Style.Fill.BackgroundColor = XLColor.DarkBlue;
        dailyHeader.Style.Font.FontColor = XLColor.White;
        dailyHeader.Style.Alignment.Horizontal =
            XLAlignmentHorizontalValues.Center;

        rowNo = 2;

        foreach (var emp in rows)
        {
            daily.Cell(rowNo, 1).Value = emp.EmpCode;
            daily.Cell(rowNo, 2).Value = emp.FullName;
            daily.Cell(rowNo, 3).Value = emp.TeamName ?? "-";

            foreach (var cell in emp.Days)
            {
                string status;

                if (cell.MissingOptOut)
                    status = "Half Day (Missed Opt-out)";
                else if (!string.IsNullOrEmpty(cell.Status))
                    status = cell.Status == "HalfDay"
                        ? "Half Day"
                        : cell.Status;
                else if (cell.IsWeekend)
                    status = "Week Off";
                else if (cell.IsHoliday)
                    status = "Public Holiday";
                else
                    status = "Not Marked";

                daily.Cell(rowNo, cell.Day + 3).Value = status;
            }

            rowNo++;
        }

        daily.Columns().AdjustToContents();
        daily.SheetView.FreezeRows(1);
        daily.SheetView.FreezeColumns(3);
        daily.RangeUsed()?.SetAutoFilter();

        // =========================================
        // DOWNLOAD EXCEL
        // =========================================
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);

        var fileName = $"Attendance_{y}_{m:D2}.xlsx";

        return File(
            stream.ToArray(),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            fileName
        );
    }


    [HttpGet]
    public IActionResult CloseMonth()
    {
        if (!AttendanceAccess.CanCloseMonth(User) || !AttendanceAccess.HasAttendanceAccess(User))
        {
            return Forbid();
        }

        var allowed = AttendancePeriodHelper.GetAllowedMonths();
        // Default to previous month when available, else current
        var selected = allowed.Count > 1 ? allowed[1] : allowed[0];

        ViewData["Title"] = "Close Month";
        ViewData["ActiveNav"] = "attendance-close";
        ViewBag.AllowedMonths = allowed;
        return View(new CloseMonthViewModel
        {
            Year = selected.Year,
            Month = selected.Month
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CloseMonth(CloseMonthViewModel model)
    {
        if (!AttendanceAccess.CanCloseMonth(User) || !AttendanceAccess.HasAttendanceAccess(User))
        {
            return Forbid();
        }

        if (!AttendancePeriodHelper.IsAllowed(model.Year, model.Month))
        {
            TempData["AttendanceError"] = "You can only close the current month or the previous month.";
            return RedirectToAction(nameof(CloseMonth));
        }

        var actorId = AttendanceAccess.GetEmployeeId(User)!.Value;
        var result = await attendance.CalculateMonthAsync(
            model.Year, model.Month, actorId, model.LockMonth);

        TempData[result.Ok ? "AttendanceSuccess" : "AttendanceError"] = result.Message;
        return RedirectToAction(nameof(CloseMonth));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SetEmployeeLock(
        int employeeId,
        int year,
        int month,
        bool lockMonth)
    {
        if (!AttendanceAccess.CanCloseMonth(User) || !AttendanceAccess.HasAttendanceAccess(User))
        {
            return Forbid();
        }

        var actorId = AttendanceAccess.GetEmployeeId(User)!.Value;
        var result = await attendance.SetEmployeeMonthLockAsync(
            employeeId, year, month, lockMonth, actorId);

        TempData[result.Ok ? "AttendanceSuccess" : "AttendanceError"] = result.Message;
        return RedirectToAction(nameof(Monthly), new { year, month, employeeId });
    }
}
