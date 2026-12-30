using DomainLayer.Interfaces;
using DomainLayer.Models.Account;
using DomainLayer.ViewModels.Admin;
using DomainLayer.ViewModels.Common;
using InfrastructureLayer.Context;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Repositories;

public sealed class UserRepository(ApplicationDbContext context) : Repository(context), IUserRepository
{
    private IQueryable<User> Users => Db.Users.Include(user => user.Profile)
        .Include(user => user.UserRoles).ThenInclude(item => item.Role);

    public Task<bool> IsUserExistPhoneNumber(string phoneNumber, CancellationToken token) =>
        Db.Users.AnyAsync(user => user.PhoneNumber == phoneNumber, token);

    public async Task CreateUser(User user, CancellationToken token) => await Db.Users.AddAsync(user, token);

    public Task<User?> GetUserByPhoneNumber(string phoneNumber, CancellationToken token) =>
        Users.SingleOrDefaultAsync(user => user.PhoneNumber == phoneNumber, token);

    public Task<User?> GetUserById(long id, CancellationToken token) =>
        Users.SingleOrDefaultAsync(user => user.Id == id, token);

    public Task<string?> GetValidSecurityStamp(long id, CancellationToken token) =>
        Db.Users.Where(user => user.Id == id && !user.IsBlocked).Select(user => user.SecurityStamp).SingleOrDefaultAsync(token);

    public Task<List<Role>> GetRoles(CancellationToken token) => Db.Roles.ToListAsync(token);

    public Task<bool> IsAnyUserInRole(string roleName, CancellationToken token) =>
        Db.Users.AnyAsync(user => !user.IsBlocked && user.UserRoles.Any(item => item.Role.Name == roleName), token);

    public Task<int> GetUsersCount(CancellationToken token) => Db.Users.CountAsync(token);

    public Task FilterUsers(PagingViewModel<UserListItemViewModel> filter, CancellationToken token)
    {
        var query = Db.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(user => (user.FirstName + " " + user.LastName).Contains(filter.Search)
                || user.PhoneNumber.Contains(filter.Search) || user.Profile!.DisplayName.Contains(filter.Search));
        return Page(query.OrderByDescending(user => user.Id).Select(user => new UserListItemViewModel
        {
            Id = user.Id, FullName = user.FirstName + " " + user.LastName, PhoneNumber = user.PhoneNumber,
            IsBlocked = user.IsBlocked, IsVerified = user.Profile != null && user.Profile.IsVerified,
            Specialty = user.Profile!.Specialty, CreatedDate = user.CreatedDate, IsMobileActive = user.IsMobileActive,
            ActiveUntil = Db.Subscriptions.Where(item => item.UserId == user.Id && item.EndDate > DateTime.UtcNow)
                .Max(item => (DateTime?)item.EndDate)
        }), filter, token);
    }

    public void RemoveUserRole(UserRole userRole) => Db.Remove(userRole);
}
