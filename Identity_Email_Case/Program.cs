using Identity_Email_Case.Context;
using Identity_Email_Case.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Identity_Email_Case.Options;
using Identity_Email_Case.Services.Abstract;
using Identity_Email_Case.Services.Concrete;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using System.Security.Claims;
using Identity_Email_Case.Security;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<EmailContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

});
/////////////////////////////////////////////////////////////////////////
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
    //Password settings
    options.Password.RequiredLength=8;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;

    //User settings
    options.User.RequireUniqueEmail = true;

    //SignIn settings
    options.SignIn.RequireConfirmedEmail = true;

    //Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    options.Tokens.PasswordResetTokenProvider =
    "PostivaPasswordReset";
})
    .AddEntityFrameworkStores<EmailContext>()
    .AddDefaultTokenProviders()
    .AddTokenProvider<PasswordResetTokenProvider>("PostivaPasswordReset");

///////////////////////////////////////////////////////////////////////
///Cookie Configuration

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Login/SignIn";
    options.AccessDeniedPath = "/Error/AccessDenied";

    options.ExpireTimeSpan=TimeSpan.FromDays(7);
    options.SlidingExpiration=true;

    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));

builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IVerificationCodeService, VerificationCodeService>();
builder.Services.AddScoped<IEmailVerificationService, EmailVerificationService>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IDraftService, DraftService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IProfileImageService,ProfileImageService>();
builder.Services.AddScoped<IPasswordResetService,PasswordResetService>();
builder.Services.AddScoped<IAnalyticsService,AnalyticsService>();

builder.Services.Configure<VerificationCodeSettings>(builder.Configuration.GetSection("VerificationCodeSettings"));
builder.Services.Configure<PasswordResetSettings>(builder.Configuration.GetSection("PasswordReset"));

builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);

    options.Cookie.Name = ".Postiva.Session";

    options.Cookie.HttpOnly = true;

    options.Cookie.IsEssential = true;

    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

    options.Cookie.SameSite = SameSiteMode.Lax;
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;


    // ==========================================
    // PROFILE PASSWORD CHANGE
    // ==========================================

    options.AddPolicy(
        "ProfilePasswordChange",
        httpContext =>
        {
            var userId = httpContext.User
                .FindFirstValue(
                    ClaimTypes.NameIdentifier);

            var partitionKey = userId
                ?? httpContext.Connection
                    .RemoteIpAddress?.ToString()
                ?? "anonymous";

            return RateLimitPartition
                .GetFixedWindowLimiter(
                    partitionKey,
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 5,

                        Window =
                            TimeSpan.FromMinutes(5),

                        QueueLimit = 0,

                        AutoReplenishment = true
                    });
        });


    // ==========================================
    // FORGOT PASSWORD
    // ==========================================

    options.AddPolicy(
        "ForgotPassword",
        httpContext =>
        {
            var ipAddress = httpContext.Connection
                .RemoteIpAddress?.ToString()
                ?? "unknown";

            return RateLimitPartition
                .GetFixedWindowLimiter(
                    ipAddress,
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 3,

                        Window =
                            TimeSpan.FromMinutes(10),

                        QueueLimit = 0,

                        AutoReplenishment = true
                    });
        });


    // ==========================================
    // RESET PASSWORD
    // ==========================================

    options.AddPolicy(
        "ResetPassword",
        httpContext =>
        {
            var ipAddress = httpContext.Connection
                .RemoteIpAddress?.ToString()
                ?? "unknown";

            return RateLimitPartition
                .GetFixedWindowLimiter(
                    ipAddress,
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10,

                        Window =
                            TimeSpan.FromMinutes(10),

                        QueueLimit = 0,

                        AutoReplenishment = true
                    });
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseRateLimiter();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Mailbox}/{action=Inbox}/{id?}");

app.Run();
