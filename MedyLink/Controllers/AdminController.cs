using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models.Account;
using DomainLayer.ViewModels.Admin;
using DomainLayer.ViewModels.Common;
using DomainLayer.ViewModels.Subscriptions;
using DomainLayer.ViewModels.Tags;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedyLink.Controllers;

[Authorize(Roles = RoleNames.Staff), Route("admin")]
public sealed class AdminController(AdminService admin, IUserRepository users, ITagRepository tags,
    SubscriptionService plans, ISubscriptionRepository subscriptions, IOrderRepository orders) : SiteBaseController
{
    private bool IsAdmin => User.IsInRole(RoleNames.Admin);

    [HttpGet("")]
    public async Task<IActionResult> Index() => View(await admin.Dashboard(IsAdmin, Token));

    [HttpGet("users")]
    public async Task<IActionResult> Users(string? search, int pageId = 1)
    {
        var filter = new PagingViewModel<UserListItemViewModel> { Search = search, PageId = pageId };
        await users.FilterUsers(filter, Token);
        return View(filter);
    }

    [HttpGet("users/{id:long}")]
    public async Task<IActionResult> Details(long id) =>
        await admin.Details(id, Token) is { } user ? View(user) : NotFound();

    [HttpPost("users/{id:long}")]
    public async Task<IActionResult> Update(long id, string operation, long[] selectedRoles)
    {
        if (!IsAdmin && operation == "roles") return Forbid();
        var result = await admin.Update(UserId, IsAdmin, id, operation, selectedRoles, Token);

        var message = result switch
        {
            AdminUpdateResult.Success => "تغییرات ثبت شد.",
            AdminUpdateResult.NotAllowedOnSelf => "برای حساب خودتان امکان این تغییر وجود ندارد.",
            AdminUpdateResult.NotAllowedByRole => "تغییر حساب‌های مدیریتی فقط توسط مدیر امکان‌پذیر است.",
            AdminUpdateResult.ProfileMissing => "این کاربر پروفایل حرفه‌ای ندارد.",
            AdminUpdateResult.MedicalCouncilNumberMissing => "برای تأیید هویت، ابتدا شمارهٔ نظام پزشکی کاربر باید ثبت شود.",
            AdminUpdateResult.UnknownOperation => "این تغییر پشتیبانی نمی‌شود.",
            _ => "کاربر یافت نشد."
        };

        Notify(message, result == AdminUpdateResult.Success);
        return RedirectToAction(nameof(Details), new { id });
    }


    [Authorize(Roles = RoleNames.Admin), HttpPost("grant")]
    public async Task<IActionResult> Grant(GrantSubscriptionViewModel model)
    {
        if (await users.GetUserById(model.UserId, Token) == null) return NotFound();
        var saved = ModelState.IsValid && await subscriptions.Activate(model.UserId, model.Days, "اشتراک مدیریتی", null, Token);
        Notify(saved ? "مدت اشتراک اضافه شد." : "تعداد روز معتبر نیست.", saved);
        return RedirectToAction(nameof(Details), new { id = model.UserId });
    }

    [HttpGet("tags")]
    public async Task<IActionResult> Tags(string? search, int pageId = 1)
    {
        var filter = new PagingViewModel<TagViewModel> { Search = search, PageId = pageId };
        await tags.FilterTags(filter, Token);
        return View(filter);
    }

    [HttpPost("tags")]
    public async Task<IActionResult> Generate(GenerateTagsViewModel model)
    {
        var saved = ModelState.IsValid && await admin.Generate(model, Token);
        Notify(saved ? "کارت‌ها ساخته شدند." : "نام سری و تعداد کارت‌ها را بررسی کنید.", saved);
        return RedirectToAction(nameof(Tags));
    }

    [HttpPost("tags/{code}")]
    public async Task<IActionResult> Toggle(string code)
    {
        var saved = await admin.Toggle(code, Token);
        Notify(saved ? "وضعیت کارت تغییر کرد." : "تغییر ممکن نشد.", saved);
        return RedirectToAction(nameof(Tags));
    }

    [Authorize(Roles = RoleNames.Admin), HttpGet("plans")]
    public async Task<IActionResult> Plans() => View(await plans.Plans(Token, false));

    [Authorize(Roles = RoleNames.Admin), HttpGet("plans/{id:long}")]
    public async Task<IActionResult> EditPlan(long id)
    {
        if (id == 0) return View(new PlanViewModel());
        return await subscriptions.GetPlan(id, Token) is { } plan ? View(SubscriptionService.Map(plan)) : NotFound();
    }

    [Authorize(Roles = RoleNames.Admin), HttpPost("plans/{id:long}")]
    public async Task<IActionResult> EditPlan(long id, PlanViewModel model)
    {
        model.Id = id;
        if (!ModelState.IsValid) return View(model);
        if (!await plans.SavePlan(model, Token)) return NotFound();
        Notify("طرح ذخیره شد.");
        return RedirectToAction(nameof(Plans));
    }

    [Authorize(Roles = RoleNames.Admin), HttpGet("orders")]
    public async Task<IActionResult> Orders(string? search, int pageId = 1)
    {
        var filter = new PagingViewModel<OrderViewModel> { Search = search, PageId = pageId };
        await orders.FilterOrders(filter, Token);
        return View(filter);
    }
}
