using System.Security.Claims;
using ApplicationLayer.Interfaces;
using DomainLayer.Models.Account;
using DomainLayer.ViewModels.Account;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace MedyLink.Controllers;

public sealed class AccountController(IUserService users) : SiteBaseController
{
    [HttpGet("/register")]
    public IActionResult Register() => User.Identity?.IsAuthenticated == true
        ? Redirect("/panel") : View(new RegisterUserViewModel());

    [HttpPost("/register"), EnableRateLimiting("accounts")]
    public async Task<IActionResult> Register(RegisterUserViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await users.RegisterUser(model, Token);
        if (user == null)
        {
            ModelState.AddModelError(nameof(model.PhoneNumber), "این شماره قبلاً ثبت شده است.");
            return View(model);
        }
        await SignIn(user, false);
        Notify("کارت شما ساخته شد. اطلاعات عمومی را کامل و سپس منتشر کنید.");
        return Redirect("/panel/edit");
    }

    [HttpGet("/login")]
    public IActionResult Login(string? returnUrl) => User.Identity?.IsAuthenticated == true
        ? Redirect(User.IsInRole(RoleNames.Admin) || User.IsInRole(RoleNames.Operator) ? "/admin" : "/panel")
        : View(new LoginUserViewModel { ReturnUrl = returnUrl });

    [HttpPost("/login"), EnableRateLimiting("accounts")]
    public async Task<IActionResult> Login(LoginUserViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await users.LoginUser(model, Token);
        if (user == null)
        {
            ModelState.AddModelError("", "شماره یا رمز اشتباه است، یا دسترسی حساب محدود شده است.");
            return View(model);
        }
        await SignIn(user, model.RememberMe);
        if (Url.IsLocalUrl(model.ReturnUrl)) return LocalRedirect(model.ReturnUrl);
        return Redirect(user.UserRoles.Any(item => item.Role.Name != RoleNames.Member) ? "/admin" : "/panel");
    }

    [Authorize, HttpPost("/logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return Redirect("/");
    }

    private Task SignIn(User user, bool remember)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()), new(ClaimTypes.Name, user.FirstName),
            new("stamp", user.SecurityStamp)
        };
        claims.AddRange(user.UserRoles.Select(item => new Claim(ClaimTypes.Role, item.Role.Name)));
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return HttpContext.SignInAsync(new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = remember });
    }
}
