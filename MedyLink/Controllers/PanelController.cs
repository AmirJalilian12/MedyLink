using ApplicationLayer.Services;
using DomainLayer.ViewModels.Profiles;
using DomainLayer.ViewModels.Tags;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedyLink.Controllers;

[Authorize, Route("panel")]
public sealed class PanelController(ProfileService profiles, SiteSettings site) : SiteBaseController
{
    [HttpGet("")]
    public async Task<IActionResult> Index() => View(await profiles.Dashboard(UserId, Token));

    [HttpGet("edit")]
    public async Task<IActionResult> Edit()
    {
        var profile = await profiles.Mine(UserId, Token);
        return View(new EditProfileViewModel
        {
            DisplayName = profile.DisplayName, Profession = profile.Profession, Specialty = profile.Specialty,
            MedicalCouncilNumber = profile.MedicalCouncilNumber, Bio = profile.Bio, Website = profile.Website,
            Slug = profile.Slug, IsPublished = profile.IsPublished, IsVerified = profile.IsVerified, Avatar = profile.Avatar
        });
    }

    [HttpPost("edit"), RequestSizeLimit(2300000)]
    public async Task<IActionResult> Edit(EditProfileViewModel model, IFormFile? photo, bool removePhoto)
    {
        var profile = await profiles.Mine(UserId, Token);
        model.IsVerified = profile.IsVerified;
        model.Avatar = profile.Avatar;
        var avatar = removePhoto ? null : profile.Avatar;
        if (!ModelState.IsValid) return View(model);
        if (photo != null)
        {
            var header = new byte[8];
            await using var input = photo.OpenReadStream();
            if (photo.Length is >= 8 and <= 2097152)
                await input.ReadExactlyAsync(header, Token);
            var extension = header switch
            {
                [137, 80, 78, 71, 13, 10, 26, 10] => ".png",
                [255, 216, 255, ..] => ".jpg",
                _ => null
            };
            if (extension == null)
            {
                ModelState.AddModelError("", "تصویر باید JPEG یا PNG و حداکثر ۲ مگابایت باشد.");
                return View(model);
            }
            avatar = Guid.NewGuid().ToString("N") + extension;
            await using var output = System.IO.File.Create(Path.Combine(site.DataDirectory, avatar));
            await photo.CopyToAsync(output, Token);
        }
        var result = await profiles.Save(profile, model, avatar, Token);
        if (result is EditProfileResult.InvalidWebsite or EditProfileResult.SlugExist)
        {
            if (photo != null) System.IO.File.Delete(Path.Combine(site.DataDirectory, avatar!));
            ModelState.AddModelError("", result == EditProfileResult.SlugExist
                ? "این نشانی قبلاً انتخاب شده است."
                : "نشانی وب‌سایت را با https:// یا http:// وارد کنید.");
            return View(model);
        }
        if (model.Avatar != null && avatar != model.Avatar)
            System.IO.File.Delete(Path.Combine(site.DataDirectory, model.Avatar));

        Notify(result == EditProfileResult.IdentityReset
            ? "ذخیره شد. چون اطلاعات هویتی تغییر کرد، نشان تأیید غیرفعال شد و پس از بازبینی مدیریت دوباره فعال می‌شود."
            : "اطلاعات کارت ذخیره شد.");
        return RedirectToAction(nameof(Index));

    }

    [HttpGet("contacts")]
    public async Task<IActionResult> Contacts() => View(ProfileService.Map(await profiles.Mine(UserId, Token)));

    [HttpPost("contact")]
    public async Task<IActionResult> Contact(ContactLinkViewModel model) =>
        Saved(ModelState.IsValid && await profiles.Contact(UserId, model, Token));

    [HttpPost("workplace")]
    public async Task<IActionResult> Workplace(WorkplaceViewModel model) =>
        Saved(ModelState.IsValid && await profiles.Workplace(UserId, model, Token));

    [HttpPost("remove")]
    public async Task<IActionResult> Remove(long id, bool workplace)
    {
        await profiles.Remove(UserId, id, workplace, Token);
        return RedirectToAction(nameof(Contacts));
    }

    private IActionResult Saved(bool saved)
    {
        Notify(saved ? "تغییرات ذخیره شد." : "شماره، پیوند یا تعداد موارد مجاز را بررسی کنید.", saved);
        return RedirectToAction(nameof(Contacts));
    }

    [HttpPost("claim")]
    public async Task<IActionResult> Claim(ClaimTagViewModel model)
    {
        var saved = ModelState.IsValid && await profiles.Claim(UserId, model.Code, Token);
        Notify(saved ? "کارت به حساب شما متصل شد." : "کد معتبر نیست یا قبلاً استفاده شده است.", saved);
        return RedirectToAction(nameof(Index));
    }
}
