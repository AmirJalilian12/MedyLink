using DomainLayer.Models.Subscriptions;

namespace DomainLayer.Interfaces
{
    public interface ISubscriptionRepository
    {
        Task<List<Plan>> GetPlans(bool onlyActive, CancellationToken cancellationToken);
        Task<Plan?> GetPlan(long id, CancellationToken cancellationToken);
        Task AddPlan(Plan plan, CancellationToken cancellationToken);

        Task AddSubscription(Subscription subscription, CancellationToken cancellationToken);
        Task<bool> Activate(long userId, int days, string title, Order? order, CancellationToken token);
        /// <summary>پایان آخرین اشتراک معتبر، یا null</summary>
        Task<DateTime?> GetActiveUntil(long userId, CancellationToken cancellationToken);
        Task<int> GetActiveSubscribersCount(CancellationToken cancellationToken);

        Task SaveChanges(CancellationToken cancellationToken);
        /// <returns>false اگر هم‌زمان درخواست دیگری رکورد را تغییر داده باشد</returns>
        Task<bool> TrySaveChanges(CancellationToken cancellationToken);
    }
}
