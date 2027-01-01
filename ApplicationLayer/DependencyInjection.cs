using ApplicationLayer.Interfaces;
using ApplicationLayer.Services;
using DomainLayer.Models.Account;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace ApplicationLayer;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ProfileService>();
        services.AddScoped<SubscriptionService>();
        services.AddScoped<OrderService>();
        services.AddScoped<AdminService>();
        return services;
    }
}
