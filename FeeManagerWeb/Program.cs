using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using FeeManagerDomain.Students;
using FeeManagerDomain.Grades;
using FeeManagerDomain.Identity;
using FeeManagerWeb.Services;
using FeeManagerWeb.Middleware;
using FeeManagerInfrastructure.Domain.Students;
using FeeManagerInfrastructure.Domain.Grades;
using FeeManagerApplication.Students;
using FeeManagerApplication.Grades;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerApplication.AcademicPeriod;
using FeeManagerInfrastructure.Domain.AcademicPeriod;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.Services;
using FeeManagerDomain.Students.Services;
using FeeManagerApplication.Finance;
using FeeManagerInfrastructure.Domain.Finance;
using FeeManagerDomain.Finance.BillSchedulling;
using FeeManagerApplication.Finance.BillSchedulling;
using FeeManagerInfrastructure.Domain.Finance.BillSchedulling;
using FeeManagerInfrastructure.Tenancy;
using FeeManagerDomain.Common.Messaging;
using FeeManagerInfrastructure.Messaging;
using FeeManagerDomain.Common;
using FeeManagerDomain.StudentServices;
using MediatR;
using QuestPDF.Infrastructure;
using FeeManagerApplication.Examinations;

// Configure QuestPDF community licence (free for small businesses)
QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// Configure Kestrel - removed hardcoded port to respect environment variable ASPNETCORE_URLS
// For Docker deployment, port is configured via ASPNETCORE_URLS environment variable

// Add services to the container.
builder.Services.AddControllersWithViews();

// Add health checks for Docker
builder.Services.AddHealthChecks();

// Messaging (SMS/Email/WhatsApp to be extended). Disabled by default.
builder.Services.Configure<GsmModemOptions>(builder.Configuration.GetSection("Messaging:GsmModem"));
builder.Services.AddScoped<ISmsRepository, FeeManagerInfrastructure.Repositories.SmsRepository>();
builder.Services.AddScoped<SerialGsmSmsProvider>(); // Direct serial provider
builder.Services.AddScoped<ISmsProvider, QueuedSmsProvider>(); // Queue-based provider (default)
builder.Services.AddScoped<IMessagingService, MessagingService>();
builder.Services.AddScoped<IMessageTemplateService, MessageTemplateService>();
builder.Services.AddHostedService<GsmIncomingSmsHostedService>(); // Incoming listener
builder.Services.AddHostedService<SmsQueueProcessorService>(); // Outgoing queue processor

// Add session support for temporary data storage
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Register EF DbContext
builder.Services.AddDbContext<FeeManagerDbContext>(options =>
    options
        .UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
        .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));

// Configure Identity
builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
    
    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
    
    // User settings
    options.User.RequireUniqueEmail = true;
    options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
    
    // Sign in settings
    options.SignIn.RequireConfirmedAccount = false;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddRoles<ApplicationRole>()
.AddEntityFrameworkStores<FeeManagerDbContext>();

// Configure authentication cookie settings
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromHours(24);
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
});

// Register role seeder
builder.Services.AddScoped<RoleSeeder>();

// Register Tenant Context for multi-tenancy
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantContext, TenantContext>();

// Register Currency Service
builder.Services.AddScoped<FeeManagerWeb.Services.ICurrencyService, FeeManagerWeb.Services.CurrencyService>();

// Register repository and application service
builder.Services.AddScoped<IStudentRepository, StudentRepository>();

// Register Grade services
builder.Services.AddScoped<IGradeRepository, GradeRepository>();

// Register Academic Period services
builder.Services.AddScoped<IAcademicPeriodRepository, AcademicPeriodRepository>();

// Register Finance services
builder.Services.AddScoped<IStudentAccountRepository, StudentAccountRepository>();
builder.Services.AddScoped<IBillPaymentLineRepository, BillPaymentLineRepository>();
builder.Services.AddScoped<IFinancialTransactionRepository, FinancialTransactionRepository>();

// Register Domain Services
builder.Services.AddScoped<IPaymentProcessor, PaymentProcessor>();
builder.Services.AddScoped<IStudentNumberGenerator, StudentNumberGenerator>();
builder.Services.AddScoped<IAdmissionNumberGenerator, AdmissionNumberGenerator>();

builder.Services.AddScoped<FeeManagerDomain.Finance.BillSchedulling.IBillScheduleRepository, BillScheduleRepository>();
// BillItem and BillSchedule are now handled via CQRS (MediatR) — no app service registration needed

// Register Student Services
builder.Services.AddScoped<IStudentServiceRepository, StudentServiceRepository>();
builder.Services.AddScoped<IServiceSubscriptionRepository, ServiceSubscriptionRepository>();

// Register Examination services
builder.Services.AddScoped<FeeManagerDomain.Examinations.ISubjectRepository, FeeManagerInfrastructure.Domain.Examinations.SubjectRepository>();
builder.Services.AddScoped<FeeManagerDomain.Examinations.IGradeSubjectAssignmentRepository, FeeManagerInfrastructure.Domain.Examinations.GradeSubjectAssignmentRepository>();
builder.Services.AddScoped<FeeManagerDomain.Examinations.ISubjectTeacherAssignmentRepository, FeeManagerInfrastructure.Domain.Examinations.SubjectTeacherAssignmentRepository>();
builder.Services.AddScoped<FeeManagerDomain.Examinations.IGradeScaleRepository, FeeManagerInfrastructure.Domain.Examinations.GradeScaleRepository>();
builder.Services.AddScoped<FeeManagerDomain.Examinations.ITermScoreSheetRepository, FeeManagerInfrastructure.Domain.Examinations.TermScoreSheetRepository>();
builder.Services.AddScoped<FeeManagerDomain.Examinations.IStudentTermReportRepository, FeeManagerInfrastructure.Domain.Examinations.StudentTermReportRepository>();
builder.Services.AddScoped<FeeManagerDomain.Examinations.Attendance.IAttendanceSessionRepository, FeeManagerInfrastructure.Domain.Examinations.AttendanceSessionRepository>();

// Register PDF generation service
builder.Services.AddScoped<IReportPdfService, ReportPdfService>();

// Register Staff services
builder.Services.AddScoped<FeeManagerDomain.Staff.IStaffRepository, FeeManagerInfrastructure.Domain.Staff.StaffRepository>();
builder.Services.AddScoped<FeeManagerDomain.Staff.Services.IStaffNumberGenerator, FeeManagerDomain.Staff.Services.StaffNumberGenerator>();

// Register Bill Assignment Service (after all dependencies are registered)
builder.Services.AddScoped<IBillAssignmentService, BillAssignmentService>();

// Register MediatR — scans Application assembly for all IRequestHandler + INotificationHandler
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(FeeManagerApplication.Finance.Commands.MakePayment.MakePaymentCommand).Assembly);
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(FeeManagerApplication.Common.Behaviors.LoggingBehavior<,>));
});

// Register Unit of Work (wraps DbContext.SaveChangesAsync — used by all command handlers)
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register payment reference generator
builder.Services.AddScoped<IPaymentReferenceGenerator, PaymentReferenceGenerator>();

var app = builder.Build();

// Seed default data including roles, tenant and admin user
using (var scope = app.Services.CreateScope())
{
    // Seed default tenant data (which includes roles and admin user creation)
    await FeeManagerWeb.DatabaseSeeder.SeedDefaultDataAsync(app.Services);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

// Add status code pages for better error handling
app.UseStatusCodePagesWithReExecute("/Error/{0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession(); // Enable session middleware

app.UseRouting();

app.UseAuthentication(); // Add authentication middleware
app.UseMiddleware<TenantResolutionMiddleware>(); // Add tenant resolution middleware
app.UseMiddleware<AuthenticationMiddleware>(); // Add custom authentication middleware
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers(); // For RESTful API support
app.MapHealthChecks("/health"); // Health check endpoint for Docker

app.Run();
