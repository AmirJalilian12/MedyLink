using System.Security.Cryptography;
using ApplicationLayer.Interfaces;
using DomainLayer.Interfaces;
using DomainLayer.Models.Account;
using DomainLayer.Models.Profiles;
using DomainLayer.ViewModels.Account;
using Microsoft.AspNetCore.Identity;

namespace ApplicationLayer.Services;

public sealed class UserService(IUserRepository users, IPasswordHasher<User> passwords) : IUserService
{
    public static string Digits(string input) => string.Concat(input.Select(character =>
        character is >= '۰' and <= '۹' or >= '٠' and <= '٩' ? (char)('0' + char.GetNumericValue(character)) : character));

    public static string NewCode() => Convert.ToHexString(RandomNumberGenerator.GetBytes(6));

    public async Task<User?> RegisterUser(RegisterUserViewModel model, CancellationToken token, bool admin = false)
    {
        var phone = Digits(model.PhoneNumber);
        if (await users.IsUserExistPhoneNumber(phone, token)) return null;
        var user = new User
        {
            PhoneNumber = phone, FirstName = model.FirstName.Trim(), LastName = model.LastName.Trim(),
            Profile = new Profile
            {
                DisplayName = model.FirstName.Trim() + " " + model.LastName.Trim(),
                Slug = "med-" + NewCode().ToLowerInvariant(), Profession = model.Profession,
                Tags = [new Tag { Code = NewCode(), Label = "کارت اصلی" }]
            }
        };
        user.Password = passwords.HashPassword(user, model.Password);
        foreach (var role in await users.GetRoles(token))
            if (role.Name == RoleNames.Member || (admin && role.Name == RoleNames.Admin))
                user.UserRoles.Add(new UserRole { Role = role });
        await users.CreateUser(user, token);
        await users.SaveChanges(token);
        return user;
    }

    public async Task<User?> LoginUser(LoginUserViewModel model, CancellationToken token)
    {
        var user = await users.GetUserByPhoneNumber(Digits(model.PhoneNumber), token);
        if (user == null || user.IsBlocked || passwords.VerifyHashedPassword(user, user.Password, model.Password)
            == PasswordVerificationResult.Failed) return null;
        return user;
    }
}
