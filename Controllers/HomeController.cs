using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RushMyBookings.Crm.Entities.Attendance;
using RushMyBookings.Crm.Models;
using RushMyBookings.Crm.Services;
using System.Globalization;
using System.Security.Claims;

namespace RushMyBookings.Crm.Controllers;

/// <summary>
/// Welcome page only — keep this thin so post-login redirect stays fast.
/// </summary>
[Authorize]
public class HomeController(ICrmDataService dataService) : Controller
{
    private static readonly TimeZoneInfo CrmTimeZone =
        TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");

    //public async Task<IActionResult> Index(string? fromDate = null, string? toDate = null)
    //{
    //    if (BookingAccessScope.For(User).OwnOnly)
    //        return Forbid();

    //    var (from, to) = ResolveWindow(fromDate, toDate);
    //    var model = await dataService.GetDashboardAsync(from, to);
    //    return View(model);
    //}
    public async Task<IActionResult> Index(string? fromDate = null, string? toDate = null)
    
    
    {
        var scope = BookingAccessScope.For(User);
        var (from, to) = ResolveWindow(fromDate, toDate);

        var model = await dataService.GetDashboardAsync(from, to, scope);
        var portal = User.FindFirst(AttendanceClaimTypes.LoginPortal)?.Value;
        ViewBag.Portal = portal;

        return View(model);
    }

    private int GetCurrentUserId()
    {
        
        var idStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idStr, out var id) ? id : 0;
    }
    private static (DateTime From, DateTime To) ResolveWindow(string? fromDate, string? toDate)
    {
        if (DateTime.TryParse(fromDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out var f)
            && DateTime.TryParse(toDate, CultureInfo.InvariantCulture, DateTimeStyles.None, out var t))
            return (f, t);

        var nowEst = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, CrmTimeZone);
        var start = nowEst.Date.AddHours(6.5);
        if (nowEst < start) start = start.AddDays(-1);
        return (start, start.AddDays(1));
    }

    [AllowAnonymous]
    public IActionResult Error()
    {
        return View();
    }
}
