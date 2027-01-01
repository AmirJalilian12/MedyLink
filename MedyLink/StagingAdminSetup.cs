using System.Text.RegularExpressions;
using DomainLayer.Interfaces;
using DomainLayer.Models.Account;

internal static class StagingAdminSetup
{
    public static async Task Apply(string data, IUserRepository users, ILogger logger)
    {
        const string prefix = "initial-admin-";
        var requests = Directory.GetFiles(data, prefix + "*.request");
        if (requests.Length != 1) return;

        var request = requests[0];
        var phone = Path.GetFileNameWithoutExtension(request)[prefix.Length..];
        if (!Regex.IsMatch(phone, "^09[0-9]{9}$")) return;

        var processing = Path.Combine(data, "initial-admin.processing");
        try
        {
            File.Move(request, processing);
            var requestedAt = File.GetLastWriteTimeUtc(processing);
            var result = await GrantFirstAdmin(users, phone, requestedAt);
            File.Move(processing, Path.Combine(data, $"initial-admin.{result}"), overwrite: true);
            logger.LogInformation("Staging administrator request: {Result}", result);
        }
        catch (IOException)
        {
            logger.LogWarning("Could not process the staging administrator request.");
        }
    }

    private static async Task<string> GrantFirstAdmin(IUserRepository users, string phone, DateTime requestedAt)
    {
        var now = DateTime.UtcNow;
        if (requestedAt < now.AddHours(-1) || requestedAt > now) return "expired";
        var user = await users.GetUserByPhoneNumber(phone, default);
        if (user == null || user.CreatedDate > requestedAt) return "missing";
        if (user.IsBlocked || user.IsDelete) return "blocked";
        if (user.UserRoles.Any(item => item.Role.Name == RoleNames.Admin)) return "already-admin";
        if (await users.IsAnyUserInRole(RoleNames.Admin, default)) return "admin-exists";

        var admin = (await users.GetRoles(default)).Single(role => role.Name == RoleNames.Admin);
        user.UserRoles.Add(new UserRole { Role = admin });
        user.SecurityStamp = Guid.NewGuid().ToString("N");
        await users.SaveChanges(default);
        return "granted";
    }
}
