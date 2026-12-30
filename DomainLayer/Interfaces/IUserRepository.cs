using DomainLayer.Models.Account;
using DomainLayer.ViewModels.Admin;
using DomainLayer.ViewModels.Common;

namespace DomainLayer.Interfaces
{
    public interface IUserRepository
    {
        Task<bool> IsUserExistPhoneNumber(string phoneNumber, CancellationToken cancellationToken);
        Task CreateUser(User user, CancellationToken cancellationToken);
        Task<User?> GetUserByPhoneNumber(string phoneNumber, CancellationToken cancellationToken);
        Task<User?> GetUserById(long id, CancellationToken cancellationToken);
        Task<string?> GetValidSecurityStamp(long id, CancellationToken cancellationToken);
        Task<List<Role>> GetRoles(CancellationToken cancellationToken);
        Task<bool> IsAnyUserInRole(string roleName, CancellationToken cancellationToken);
        Task<int> GetUsersCount(CancellationToken cancellationToken);
        Task FilterUsers(PagingViewModel<UserListItemViewModel> filter, CancellationToken cancellationToken);
        void RemoveUserRole(UserRole userRole);
        Task SaveChanges(CancellationToken cancellationToken);
    }
}
