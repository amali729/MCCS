using MCCS1.Data;
using MCCS1.Services;
using MCCS1.Middleware;

using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using MCCS1;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSession();
builder.Services.AddSignalR();
builder.Services.AddSingleton<LocalForumService>();


// Register the MCCS1Context with the dependency injection container
builder.Services.AddDbContext<MCCS1Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddHostedService<NotificationBackgroundService>();

builder.Services.AddScoped<AppointmentService>();
builder.Services.AddScoped<DoctorScheduleGeneratorService>();
builder.Services.AddHostedService<NotificationBackgroundService>();

//builder.Services.AddSingleton<ReportService>();
builder.Logging.ClearProviders();
builder.Logging.AddConsole(); // ··ÿ»«⁄… ›Ì «·ﬂ
//builder.Services.AddScoped<DatabaseBackupService>();

// À„ √ﬂ„· »‰«¡ «· ÿ»Ìﬁ
// Change this to your actual connection stri



builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
    });

// ≈÷«›… «·‹ Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // „œ… «·Ã·”… «· Ì  —ÌœÂ«
});
builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseSession();
app.UseHttpsRedirection();
//app.UseMiddleware<WafMiddleware>();

app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapHub<NotificationHub>("/notificationHub");
QuestPDF.Settings.License = LicenseType.Community;

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");


app.MapControllerRoute(

    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
