using DomainLayer.Interfaces;
using DomainLayer.Models.Account;
using DomainLayer.Models.Subscriptions;
using InfrastructureLayer.Context;
using InfrastructureLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace InfrastructureLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connection)
    {
        services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connection));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProfileRepository, ProfileRepository>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        return services;
    }

    public static async Task InitializeDatabase(this IServiceProvider provider)
    {
        var database = provider.GetRequiredService<ApplicationDbContext>();
        await database.Database.EnsureCreatedAsync();
        await database.UpgradeOrderTracking();
        await database.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS ProfileMedia (
                ProfileId INTEGER NOT NULL REFERENCES Profiles(Id) ON DELETE CASCADE,
                Kind INTEGER NOT NULL,
                Position INTEGER NOT NULL,
                FileName TEXT NOT NULL,
                PRIMARY KEY (ProfileId, Kind, Position)
            );
            """);
        if (!await database.Roles.AnyAsync())
            database.Roles.AddRange(
                new Role { Name = RoleNames.Member, Title = "عضو" },
                new Role { Name = RoleNames.Operator, Title = "اپراتور" },
                new Role { Name = RoleNames.Admin, Title = "مدیر کل" });
        if (!await database.Plans.AnyAsync())
            database.Plans.AddRange(
                new Plan { Title = "یک‌ماهه", Price = 99000, DurationDays = 30, DisplayOrder = 1 },
                new Plan { Title = "سه‌ماهه", Price = 249000, DurationDays = 90, DisplayOrder = 2 },
                new Plan { Title = "یک‌ساله", Price = 790000, DurationDays = 365, DisplayOrder = 3 });
        await database.SaveChangesAsync();
    }
}
