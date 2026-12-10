using ClosedXML.Excel;
using RushMyBookings.Crm.ViewModels.Reports;

namespace RushMyBookings.Crm.Services;

public static class EmployeeExcelWriter
{
    private static readonly string[] Headers =
    [
        "Emp Code", "First Name", "Last Name", "Email", "Phone",
        "Department", "Designation", "Team", "Reporting Lead",
        "Role", "Join Date", "Status",
        "Total Days", "Total Attendance", "WFH", "Total Half Day",
        "Total Leave", "Total Absent", "Attendance %"
    ];

    public static byte[] Build(IReadOnlyList<EmployeeReportRow> rows, int year, int month)
    {
        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add(new DateTime(year, month, 1).ToString("MMM yyyy"));

        for (var c = 0; c < Headers.Length; c++)
        {
            ws.Cell(1, c + 1).Value = Headers[c];
        }

        var header = ws.Range(1, 1, 1, Headers.Length);
        header.Style.Font.Bold = true;
        header.Style.Font.FontColor = XLColor.White;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");

        var r = 2;
        foreach (var row in rows)
        {
            var col = 1;

            ws.Cell(r, col++).Value = row.EmpCode;
            ws.Cell(r, col++).Value = row.FirstName;
            ws.Cell(r, col++).Value = row.LastName ?? "";
            ws.Cell(r, col++).Value = row.Email;
            ws.Cell(r, col++).Value = row.Phone ?? "";
            ws.Cell(r, col++).Value = row.Department ?? "";
            ws.Cell(r, col++).Value = row.Designation ?? "";
            ws.Cell(r, col++).Value = row.TeamName ?? "";
            ws.Cell(r, col++).Value = row.ReportingLeadName ?? "";
            ws.Cell(r, col++).Value = row.RoleCode ?? "";

            ws.Cell(r, col).Value = row.JoinDate;
            ws.Cell(r, col++).Style.DateFormat.Format = "dd-MMM-yyyy";

            ws.Cell(r, col++).Value = row.IsActive ? "Active" : "Inactive";

            SetNumber(ws.Cell(r, col++), row.WorkingDays);
            SetNumber(ws.Cell(r, col++), row.TotalAttendance);
            SetNumber(ws.Cell(r, col++), row.WfhDays);
            SetNumber(ws.Cell(r, col++), row.HalfDays);
            SetNumber(ws.Cell(r, col++), row.LeaveDays);
            SetNumber(ws.Cell(r, col++), row.AbsentDays);

            var pctCell = ws.Cell(r, col);
            if (row.AttendancePercent.HasValue)
            {
                pctCell.Value = (double)row.AttendancePercent.Value;
                pctCell.Style.NumberFormat.Format = "0.00";
            }
            else
            {
                pctCell.Value = "—";
            }

            r++;
        }

        if (rows.Count > 0)
        {
            ws.Range(1, 1, r - 1, Headers.Length).SetAutoFilter();
        }

        ws.SheetView.FreezeRows(1);
        ws.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        workbook.SaveAs(ms);
        return ms.ToArray();
    }

    private static void SetNumber(IXLCell cell, int? value)
    {
        if (value.HasValue)
        {
            cell.Value = value.Value;
        }
        else
        {
            cell.Value = "—";
        }
    }
}