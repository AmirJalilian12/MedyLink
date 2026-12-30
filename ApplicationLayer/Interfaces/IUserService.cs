using DomainLayer.Models.Account;
using DomainLayer.ViewModels.Account;

namespace ApplicationLayer.Interfaces;

public interface IUserService
{
    Task<User?> RegisterUser(RegisterUserViewModel model, CancellationToken token, bool admin = false);
    Task<User?> LoginUser(LoginUserViewModel model, CancellationToken token);
}
