using System.Text;
using ApplicationLayer.Services;
using DomainLayer.Interfaces;
using DomainLayer.Models.Profiles;
using DomainLayer.ViewModels.Profiles;
using MedyLink.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QRCoder;

namespace MedyLink.Controllers;

public sealed class CardController(ProfileService profiles, ITagRepository tags, SiteSettings site) : SiteBaseController
{
    [HttpGet("/p/{slug}")]
    public async Task<IActionResult> Index(string slug) =>
        Display(await profiles.Read(slug, Token, VisitSource.Direct));

    [HttpGet("/t/{code}")]
    public async Task<IActionResult> Scan(string code, string? via)
    {
        var tag = await tags.GetByCode(code.ToUpperInvariant(), Token);
        if (tag is not { IsActive: true, Profile: not null }) return Display(null);
        var card = await profiles.Read(tag.Profile.Slug, Token, via == "qr" ? VisitSource.Qr : VisitSource.Nfc);
        if (card != null) await tags.IncreaseScanCount(tag.Id, Token);
        return Display(card);
    }

    private IActionResult Display(PublicProfileViewModel? card)
    {
        if (card != null) return View("Index", card);
        Response.StatusCode = 404;
        return View("Unavailable");
    }

    [Authorize, HttpGet("/panel/preview")]
    public async Task<IActionResult> Preview() => Display(ProfileService.Map(await profiles.Mine(UserId, Token)));

    [HttpGet("/sample")]
    public IActionResult Sample() => Display(Example());

    private static PublicProfileViewModel Example() => new()
    {
        DisplayName = "دکتر سارا مهران", Specialty = "متخصص قلب و عروق", Slug = "sample",
        Avatar = "portrait.png", IsVisible = true, Profession = ProfessionType.Physician,
        Bio = "در زمینهٔ پیشگیری، تشخیص و درمان بیماری‌های قلبی فعالیت می‌کنم. برای هماهنگی وقت ویزیت با مطب تماس بگیرید.",
        ContactLinks = [
            new() { Type = ContactType.Phone, Value = "02100000000", Title = "تماس با مطب" },
            new() { Type = ContactType.Email, Value = "sara@example.com" }
        ],
        Workplaces = [new() { Name = "کلینیک قلب مهر", Address = "تهران، خیابان ولیعصر، بالاتر از پارک ساعی",
            WorkingHours = "شنبه تا چهارشنبه، ساعت ۱۶ تا ۲۰" }]
    };

    [HttpGet("/sample/qr")]
    public IActionResult SampleQr() => QrImage("/sample");

    [Authorize, HttpGet("/qr/{code}")]
    public async Task<IActionResult> Qr(string code)
    {
        var tag = await tags.GetByCode(code, Token);
        if (tag == null || (tag.Profile?.UserId != UserId && !User.IsInRole("Admin") && !User.IsInRole("Operator")))
            return NotFound();
        return QrImage($"/t/{tag.Code}?via=qr");
    }

    private IActionResult QrImage(string path) =>
        File(PngByteQRCodeHelper.GetQRCode(site.Origin + path, QRCodeGenerator.ECCLevel.Q, 12), "image/png");

    private async Task<PublicProfileViewModel?> VisibleCard(string slug)
    {
        var card = await profiles.Read(slug, Token);
        if (card == null && User.Identity?.IsAuthenticated == true)
        {
            var mine = await profiles.Mine(UserId, Token);
            if (mine.Slug == slug) card = ProfileService.Map(mine);
        }
        return card;
    }

    [HttpGet("/p/{slug}/media/{fileName}")]
    public async Task<IActionResult> Media(string slug, string fileName, [FromServices] ProfileMediaStore store)
    {
        var card = await VisibleCard(slug);
        var item = card?.Media.SingleOrDefault(media => media.FileName == fileName);
        if (item == null || ProfileMediaStore.ContentType(item.FileName) is not { } type) return NotFound();
        var path = store.FilePath(item.FileName);
        if (!System.IO.File.Exists(path)) return NotFound();
        return PhysicalFile(path, type, enableRangeProcessing: true);
    }

    [HttpGet("/p/{slug}/photo")]
    public async Task<IActionResult> Photo(string slug)
    {
        var card = await VisibleCard(slug);
        if (card?.Avatar == null) return NotFound();
        return PhysicalFile(Path.Combine(site.DataDirectory, card.Avatar),
            card.Avatar.EndsWith(".png") ? "image/png" : "image/jpeg");
    }

    [HttpGet("/sample/contact.vcf")]
    [HttpGet("/p/{slug}/contact.vcf")]
    public async Task<IActionResult> Contact(string? slug)
    {
        var card = slug == null ? Example() : await profiles.Read(slug, Token);
        if (card == null) return NotFound();
        static string Escape(string value) => value.Replace("\\", "\\\\").Replace(";", "\\;")
            .Replace(",", "\\,").ReplaceLineEndings("\\n");
        var lines = new List<string> { "BEGIN:VCARD", "VERSION:3.0", $"FN:{Escape(card.DisplayName)}",
            $"N:{Escape(card.DisplayName)};;;;" };
        if (card.Specialty != null) lines.Add("TITLE:" + Escape(card.Specialty));
        foreach (var link in card.ContactLinks)
        {
            if (link.Type is ContactType.Mobile or ContactType.Phone)
                lines.Add("TEL:" + Escape(UserService.Digits(link.Value)));
            if (link.Type == ContactType.Email) lines.Add("EMAIL:" + Escape(link.Value));
        }
        foreach (var place in card.Workplaces)
        {
            if (place.Phone != null) lines.Add("TEL;TYPE=WORK:" + Escape(UserService.Digits(place.Phone)));
            if (place.Address != null) lines.Add($"ADR;TYPE=WORK:;;{Escape(place.Address)};;;;");
        }
        if (card.Website != null) lines.Add("URL:" + Escape(card.Website));
        lines.Add("END:VCARD");
        return File(Encoding.UTF8.GetBytes(string.Join("\r\n", lines) + "\r\n"), "text/vcard", card.Slug + ".vcf");
    }
}
