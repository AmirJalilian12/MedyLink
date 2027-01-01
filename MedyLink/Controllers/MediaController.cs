using ApplicationLayer.Services;
using DomainLayer.Models.Profiles;
using MedyLink.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedyLink.Controllers;

[Authorize, Route("panel/media")]
public sealed class MediaController(ProfileService profiles, ProfileMediaStore store) : SiteBaseController
{
    [HttpGet("")]
    public async Task<IActionResult> Index() => View(ProfileService.Map(await profiles.Mine(UserId, Token)));

    [HttpPost("upload"), RequestSizeLimit(27_000_000)]
    public async Task<IActionResult> Upload(MediaKind? kind, List<IFormFile> files)
    {
        if (!ModelState.IsValid || kind == null) return BadRequest();
        var error = await store.Upload(await profiles.Mine(UserId, Token), kind.Value, files, Token);
        Notify(error ?? "رسانه روی کارت ذخیره شد.", error == null);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("remove")]
    public async Task<IActionResult> Remove(string fileName)
    {
        if (!await store.Remove(await profiles.Mine(UserId, Token), fileName, Token)) return NotFound();
        Notify("فایل از کارت حذف شد.");
        return RedirectToAction(nameof(Index));
    }
}
