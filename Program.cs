using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using RushMyBookings.Crm.Data;
using RushMyBookings.Crm.Middleware;
using RushMyBookings.Crm.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/Login";
        // Long enough for installed-app "stay signed in"; each SignIn still sets ExpiresUtc.
        options.ExpireTimeSpan = TimeSpan.FromDays(365);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var useLocalDb = ConnectionStringFactory.IsLocalMode(builder.Configuration);
var connectionString = ConnectionStringFactory.Build(builder.Configuration);
var serverVersion = new MySqlServerVersion(new Version(8, 0, 36));

builder.Logging.AddConsole();
Console.WriteLine(useLocalDb
    ? "Database mode: Local (database/rushmybookings_crms.sql via Docker or setup-database.ps1)"
    : "Database mode: Remote (AWS MySQL)");

builder.Services.AddDbContext<CrmDbContext>(options =>
    options.UseMySql(connectionString, serverVersion, mySqlOptions =>
        mySqlOptions.EnableRetryOnFailure(maxRetryCount: 3)));

var attendanceCs = builder.Configuration.GetConnectionString("AttendanceSqlServer");
if (string.IsNullOrWhiteSpace(attendanceCs))
{
    throw new InvalidOperationException("Missing ConnectionStrings:AttendanceSqlServer in configuration.");
}

Console.WriteLine("Attendance database: SQL Server");

builder.Services.AddDbContext<AttendanceDbContext>(options =>
    options.UseSqlServer(attendanceCs, sql => sql.EnableRetryOnFailure(maxRetryCount: 3)));

// IT Staffing shares the Internal SQL Server (separate tables). Same login; new Internal nav tab.
builder.Services.AddDbContext<StaffingDbContext>(options =>
    options.UseSqlServer(attendanceCs, sql => sql.EnableRetryOnFailure(maxRetryCount: 3)));

builder.Services.AddScoped<ICrmDataService, CrmDataService>();
builder.Services.AddScoped<IBookingFileService, BookingFileService>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();
builder.Services.AddScoped<IStaffingService, StaffingService>();
builder.Services.AddScoped<IIpAccessService, IpAccessService>();
builder.Services.AddScoped<IRolePermissionService, RolePermissionService>();
builder.Services.Configure<VapidOptions>(builder.Configuration.GetSection(VapidOptions.SectionName));
builder.Services.AddScoped<IPushNotificationService, PushNotificationService>();
builder.Services.AddHostedService<DatabaseWarmupHostedService>();
builder.Services.AddHostedService<AttendanceAutoLockHostedService>();
builder.Services.AddHostedService<LoginReminderHostedService>();
builder.Services.AddScoped<ILeaveService, LeaveService>();
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    o.KnownNetworks.Clear(); o.KnownProxies.Clear();
});
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
var contentTypes = new FileExtensionContentTypeProvider();
contentTypes.Mappings[".webmanifest"] = "application/manifest+json";
app.UseStaticFiles(new StaticFileOptions
{
    ContentTypeProvider = contentTypes,
    OnPrepareResponse = ctx =>
    {
        // Don't let browsers keep an old service worker forever
        if (string.Equals(ctx.File.Name, "sw.js", StringComparison.OrdinalIgnoreCase))
            ctx.Context.Response.Headers.CacheControl = "no-cache";
    }
});
app.UseRouting();
app.UseForwardedHeaders();
app.UseAuthentication();

app.UseAuthorization();
// After auth so System Administrator can skip device + IP rules
app.UseDeviceRestriction();
app.UseIpRestriction();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
