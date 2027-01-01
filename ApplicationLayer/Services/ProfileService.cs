using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using DomainLayer.Interfaces;
using DomainLayer.Models.Profiles;
using DomainLayer.ViewModels.Profiles;
using DomainLayer.ViewModels.Tags;

namespace ApplicationLayer.Services;

public sealed class ProfileService(IProfileRepository profiles, ITagRepository tags, ISubscriptionRepository subscriptions)
{
    public async Task<Profile> Mine(long userId, CancellationToken token) =>
        await profiles.GetByUserId(userId, token) ?? throw new InvalidOperationException("Missing member profile");

    public static bool WebAddress(string? address) =>
        Uri.TryCreate(address, UriKind.Absolute, out var uri) && uri.Scheme is "https" or "http"
        && uri.UserInfo == "" && !address.Any(char.IsControl);

    public static string? Link(ContactType type, string raw)
    {
        var value = raw.Trim();
        var phone = UserService.Digits(value).Replace(" ", "").Replace("-", "");
        if (type is ContactType.Phone or ContactType.Mobile or ContactType.WhatsApp)
        {
            if (!Regex.IsMatch(phone, @"^\+?[0-9]{5,15}$")) return null;
            if (type != ContactType.WhatsApp) return "tel:" + phone;
            return "https://wa.me/" + (phone.StartsWith('0') ? "98" + phone[1..] : phone.TrimStart('+'));
        }
        if (type == ContactType.Email)
            return new EmailAddressAttribute().IsValid(value) && !value.Contains('?') && !value.Contains('%')
                ? "mailto:" + value : null;
        if (WebAddress(value)) return value;
        var handle = value.TrimStart('@');
        if (!Regex.IsMatch(handle, "^[A-Za-z0-9._-]+$")) return null;
        return type switch
        {
            ContactType.Instagram => "https://www.instagram.com/" + handle,
            ContactType.Telegram => "https://t.me/" + handle,
            ContactType.Bale => "https://ble.ir/" + handle,
            ContactType.Eitaa => "https://eitaa.com/" + handle,
            ContactType.LinkedIn => "https://www.linkedin.com/in/" + handle,
            _ => null
        };
    }

    public async Task<EditProfileResult> Save(Profile profile, EditProfileViewModel model, string? avatar, CancellationToken token)
    {
        var slug = model.Slug.ToLowerInvariant();
        if (model.Website != null && !WebAddress(model.Website)) return EditProfileResult.InvalidWebsite;
        if (await profiles.IsSlugExist(slug, profile.Id, token)) return EditProfileResult.SlugExist;

        static bool Changed(string? a, string? b) =>
            !string.Equals(a?.Trim(), b?.Trim(), StringComparison.Ordinal);

        var resetVerification = profile.IsVerified && (
            Changed(profile.DisplayName, model.DisplayName) ||
            profile.Profession != model.Profession ||
            Changed(profile.Specialty, model.Specialty) ||
            Changed(profile.MedicalCouncilNumber, model.MedicalCouncilNumber));

        if (resetVerification) profile.IsVerified = false;

        profile.DisplayName = model.DisplayName.Trim();
        profile.Slug = slug;
        profile.Profession = model.Profession;
        profile.Specialty = model.Specialty?.Trim();
        profile.MedicalCouncilNumber = model.MedicalCouncilNumber?.Trim();
        profile.Website = model.Website;
        profile.Bio = model.Bio;
        profile.Avatar = avatar;
        profile.IsPublished = model.IsPublished;
        await profiles.SaveChanges(token);

        return resetVerification ? EditProfileResult.IdentityReset : EditProfileResult.Success;
    }

    public async Task<bool> Contact(long userId, ContactLinkViewModel model, CancellationToken token)
    {
        var profile = await Mine(userId, token);
        if (Link(model.Type, model.Value) == null) return false;
        var link = profile.ContactLinks.SingleOrDefault(item => item.Id == model.Id);
        if (link == null)
        {
            if (model.Id != 0 || profile.ContactLinks.Count >= 20) return false;
            link = new ContactLink();
            profile.ContactLinks.Add(link);
        }
        link.Type = model.Type;
        link.Title = model.Title;
        link.Value = model.Value.Trim();
        link.DisplayOrder = model.DisplayOrder;
        await profiles.SaveChanges(token);
        return true;
    }

    public async Task<bool> Workplace(long userId, WorkplaceViewModel model, CancellationToken token)
    {
        var profile = await Mine(userId, token);
        if ((model.MapUrl != null && !WebAddress(model.MapUrl)) ||
            (model.Phone != null && Link(ContactType.Phone, model.Phone) == null)) return false;
        var place = profile.Workplaces.SingleOrDefault(item => item.Id == model.Id);
        if (place == null)
        {
            if (model.Id != 0 || profile.Workplaces.Count >= 10) return false;
            place = new Workplace();
            profile.Workplaces.Add(place);
        }
        place.Name = model.Name;
        place.Address = model.Address;
        place.WorkingHours = model.WorkingHours;
        place.MapUrl = model.MapUrl;
        place.Phone = model.Phone;
        await profiles.SaveChanges(token);
        return true;
    }

    public async Task Remove(long userId, long id, bool workplace, CancellationToken token)
    {
        var profile = await Mine(userId, token);
        if (workplace && profile.Workplaces.SingleOrDefault(item => item.Id == id) is { } place)
            profiles.RemoveWorkplace(place);
        if (!workplace && profile.ContactLinks.SingleOrDefault(item => item.Id == id) is { } link)
            profiles.RemoveContactLink(link);
        await profiles.SaveChanges(token);
    }

    public async Task<bool> Claim(long userId, string code, CancellationToken token)
    {
        var tag = await tags.GetByCode(code.Trim().ToUpperInvariant(), token);
        if (tag is not { IsActive: true, ProfileId: null }) return false;
        tag.ProfileId = (await Mine(userId, token)).Id;
        return await tags.TrySaveChanges(token);
    }

    public async Task<PublicProfileViewModel?> Read(string slug, CancellationToken token, VisitSource? source = null)
    {
        var profile = await profiles.GetBySlug(slug.ToLowerInvariant(), token);
        if (profile is not { IsPublished: true, User.IsBlocked: false }
            || await subscriptions.GetActiveUntil(profile.UserId, token) == null) return null;
        if (source.HasValue)
        {
            await profiles.AddVisit(new ProfileVisit { ProfileId = profile.Id, Source = source.Value }, token);
            await profiles.SaveChanges(token);
        }
        return Map(profile, true);
    }

    public static PublicProfileViewModel Map(Profile profile, bool visible = false) => new()
    {
        Id = profile.Id, UserId = profile.UserId, DisplayName = profile.DisplayName, Slug = profile.Slug,
        Profession = profile.Profession, Specialty = profile.Specialty, MedicalCouncilNumber = profile.MedicalCouncilNumber,
        Bio = profile.Bio, Website = profile.Website, Avatar = profile.Avatar, IsVerified = profile.IsVerified, IsVisible = visible,
        Media = profile.Media.OrderBy(item => item.Position)
            .Select(item => new ProfileMediaViewModel(item.Kind, item.FileName)).ToList(),
        ContactLinks = profile.ContactLinks.OrderBy(link => link.DisplayOrder).ThenBy(link => link.Id)
            .Select(link => new ContactLinkViewModel
            {
                Id = link.Id, Type = link.Type, Value = link.Value, Title = link.Title, DisplayOrder = link.DisplayOrder
            }).ToList(),
        Workplaces = profile.Workplaces.Select(place => new WorkplaceViewModel
        {
            Id = place.Id, Address = place.Address, Name = place.Name, Phone = place.Phone,
            WorkingHours = place.WorkingHours, MapUrl = place.MapUrl
        }).ToList()
    };

    public async Task<UserDashboardViewModel> Dashboard(long userId, CancellationToken token)
    {
        var profile = await Mine(userId, token);
        return new UserDashboardViewModel
        {
            Slug = profile.Slug, DisplayName = profile.DisplayName, IsPublished = profile.IsPublished,
            HasContact = profile.ContactLinks.Count > 0, ActiveUntil = await subscriptions.GetActiveUntil(userId, token),
            Visits = await profiles.GetVisits(profile.Id, DateTime.UtcNow.AddDays(-30), token),
            Cards = (await tags.GetByUserId(userId, token)).Select(tag => new TagViewModel
            {
                Code = tag.Code, Label = tag.Label, IsActive = tag.IsActive, ScanCount = tag.ScanCount
            }).ToList()
        };
    }
}
