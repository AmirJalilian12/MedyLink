using System.Security.Claims;
using System.Text.RegularExpressions;
using System.Threading.RateLimiting;
using ApplicationLayer;
using ApplicationLayer.Interfaces;
using DomainLayer.Interfaces;
using DomainLayer.Models.Account;
using DomainLayer.ViewModels.Account;
using DomainLayer.ViewModels.Common;
using InfrastructureLayer;
using InfrastructureLayer.Payments;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var release = Environment.GetEnvironmentVariable("MEDCODE_RELEASE");
var binaries = new DirectoryInfo(AppContext.BaseDirectory);
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = release != null && binaries.Name == $"release-{release}" ? binaries.Parent!.FullName : null
});
var config = builder.Configuration;
var development = builder.Environment.IsDevelopment();
var origin = config["PublicUrl"]?.TrimEnd('/') ?? (development ? "http://localhost:5220" : "");
var httpTest = builder.Environment.IsStaging() && config.GetValue<bool>("AllowHttpTest") &&
    string.IsNullOrWhiteSpace(config["Payment:MerchantId"]) && origin.StartsWith("http://", StringComparison.OrdinalIgnoreCase);
if (!Uri.TryCreate(origin, UriKind.Absolute, out var address) || address.AbsolutePath != "/" ||
    address.Query != "" || address.Fragment != "" || address.UserInfo != "" ||
    (address.Scheme != "https" && (!(development || httpTest) || address.Scheme != "http")))
    throw new InvalidOperationException("Set PublicUrl to the HTTPS origin of this site.");
var data = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(data);
builder.Services.AddSingleton(new SiteSettings(origin, data, !string.IsNullOrWhiteSpace(config["Payment:MerchantId"])));
builder.Services.AddScoped<MedyLink.Services.ProfileMediaStore>();
builder.Services.AddInfrastructure(config.GetConnectionString("Default") ??
    $"Data Source={Path.Combine(data, development ? "development.db" : "medylink.db")}");
builder.Services.AddApplication();
if (development && string.IsNullOrWhiteSpace(config["Payment:MerchantId"]))
    builder.Services.AddScoped<IPaymentGateway, DevelopmentGateway>();
else
    builder.Services.AddHttpClient<IPaymentGateway, ZarinPalGateway>(client => client.Timeout = TimeSpan.FromSeconds(20));

builder.Services.AddControllersWithViews(options => options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.LoginPath = "/login";
    options.Cookie.Name = "MedyLink.Auth";
    options.Cookie.SecurePolicy = development || httpTest ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = 403;
        return Task.CompletedTask;
    };
    options.Events.OnValidatePrincipal = async context =>
    {
        var users = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
        if (!long.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            || await users.GetValidSecurityStamp(id, context.HttpContext.RequestAborted) is not { } stamp
            || stamp != context.Principal!.FindFirstValue("stamp"))
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync();
        }
    };
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = 429;
    options.AddPolicy("accounts", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        key => new FixedWindowRateLimiterOptions { PermitLimit = 15, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope())
{
    var services = scope.ServiceProvider;
    await services.InitializeDatabase();
    if (app.Environment.IsStaging())
        await StagingAdminSetup.Apply(data, services.GetRequiredService<IUserRepository>(), app.Logger);
    if (config["Admin:Phone"] is { Length: > 0 } phone &&
        !await services.GetRequiredService<IUserRepository>().IsAnyUserInRole(RoleNames.Admin, default))
    {
        if (!Regex.IsMatch(phone, Patterns.Mobile) || config["Admin:Password"] is not { Length: >= 12 and <= 100 } password)
            throw new InvalidOperationException("Set Admin:Phone and a unique Admin:Password (12-100 characters).");
        var admin = await services.GetRequiredService<IUserService>().RegisterUser(new RegisterUserViewModel
        {
            FirstName = "مدیر", LastName = "مدکد", PhoneNumber = phone, Password = password
        }, default, admin: true);
        if (admin == null) throw new InvalidOperationException("Use an unused phone number for initial admin.");
    }
}

if (!development)
{
    app.UseExceptionHandler("/error");
}
if (!development && !httpTest)
{
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.Use(async (context, next) =>
{
    context.Response.Headers.XContentTypeOptions = "nosniff";
    if (context.Request.Path.StartsWithSegments("/panel") || context.Request.Path.StartsWithSegments("/admin") ||
        context.Request.Path.StartsWithSegments("/payment"))
        context.Response.Headers.CacheControl = "no-store";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    context.Response.Headers.ContentSecurityPolicy = "default-src 'self'; img-src 'self' data:; frame-ancestors 'none'; base-uri 'self'";
    try { await next(); }
    catch (DbUpdateException error) when (!context.Response.HasStarted &&
        (error is DbUpdateConcurrencyException || error.InnerException is Microsoft.Data.Sqlite.SqliteException { SqliteErrorCode: 19 }))
    {
        context.Response.StatusCode = 409;
        await context.Response.WriteAsync("اطلاعات تغییر کرده یا تکراری است. صفحه را تازه کنید.");
    }
});
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public record SiteSettings(string Origin, string DataDirectory, bool PaymentsConfigured);
