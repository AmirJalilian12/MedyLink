using DomainLayer.Interfaces;
using DomainLayer.Models.Account;
using DomainLayer.Models.Profiles;
using DomainLayer.ViewModels.Admin;
using DomainLayer.ViewModels.Tags;

namespace ApplicationLayer.Services;

public sealed class AdminService(IUserRepository users, IProfileRepository profiles,
    ITagRepository tags, ISubscriptionRepository subscriptions, IOrderRepository orders)
{
    public async Task<AdminDashboardViewModel> Dashboard(bool financial, CancellationToken token) => new()
    {
        UsersCount = await users.GetUsersCount(token),
        ActiveSubscriptionsCount = await subscriptions.GetActiveSubscribersCount(token),
        WaitingVerificationCount = await profiles.GetWaitingVerificationCount(token),
        PaidLast30Days = financial ? await orders.GetPaidAmount(DateTime.UtcNow.AddDays(-30), token) : 0
    };

    public async Task<UserDetailViewModel?> Details(long id, CancellationToken token)
    {
        var user = await users.GetUserById(id, token);
        if (user == null) return null;
        return new UserDetailViewModel
        {
            Id = id, FullName = user.FirstName + " " + user.LastName, PhoneNumber = user.PhoneNumber,
            DisplayName = user.Profile?.DisplayName, Specialty = user.Profile?.Specialty, Slug = user.Profile?.Slug,
            MedicalCouncilNumber = user.Profile?.MedicalCouncilNumber, IsVerified = user.Profile?.IsVerified == true,
            IsBlocked = user.IsBlocked, ActiveUntil = await subscriptions.GetActiveUntil(id, token),
            SelectedRoles = user.UserRoles.Select(item => item.RoleId).ToList(),
            Roles = (await users.GetRoles(token)).Select(role => new RoleViewModel
                { Id = role.Id, Title = role.Title, Name = role.Name }).ToList()
        };
    }
    public async Task<AdminUpdateResult> Update(long actor, bool admin, long id, string operation, long[] roles, CancellationToken token)
    {
        var user = await users.GetUserById(id, token);
        if (user == null) return AdminUpdateResult.UserNotFound;
        if (id == actor) return AdminUpdateResult.NotAllowedOnSelf;
        if (!admin && user.UserRoles.Any(item => item.Role.Name != RoleNames.Member))
            return AdminUpdateResult.NotAllowedByRole;

        switch (operation)
        {
            case "verify":
                if (user.Profile == null) return AdminUpdateResult.ProfileMissing;
                if (user.Profile.IsVerified)
                {
                    user.Profile.IsVerified = false;
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(user.Profile.MedicalCouncilNumber))
                        return AdminUpdateResult.MedicalCouncilNumberMissing;
                    user.Profile.IsVerified = true;
                }
                break;

            case "block":
                user.IsBlocked = !user.IsBlocked;
                user.SecurityStamp = Guid.NewGuid().ToString("N");
                break;

            case "roles" when admin:
                foreach (var role in await users.GetRoles(token))
                {
                    var current = user.UserRoles.SingleOrDefault(item => item.RoleId == role.Id);
                    if (roles.Contains(role.Id) || role.Name == RoleNames.Member)
                    {
                        if (current == null) user.UserRoles.Add(new UserRole { Role = role });
                    }
                    else if (current != null) users.RemoveUserRole(current);
                }
                user.SecurityStamp = Guid.NewGuid().ToString("N");
                break;

            default:
                return AdminUpdateResult.UnknownOperation;
        }

        await users.SaveChanges(token);
        return AdminUpdateResult.Success;
    }

    public async Task<bool> Generate(GenerateTagsViewModel model, CancellationToken token)
    {
        await tags.AddRange(Enumerable.Range(0, model.Count)
            .Select(index => new Tag { Code = UserService.NewCode(), Label = model.Label }), token);
        return await tags.TrySaveChanges(token);
    }

    public async Task<bool> Toggle(string code, CancellationToken token)
    {
        var tag = await tags.GetByCode(code, token);
        if (tag == null) return false;
        tag.IsActive = !tag.IsActive;
        return await tags.TrySaveChanges(token);
    }
}
