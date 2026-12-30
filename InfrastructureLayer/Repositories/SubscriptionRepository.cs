using DomainLayer.Interfaces;
using DomainLayer.Models.Subscriptions;
using DomainLayer.ViewModels.Common;
using DomainLayer.ViewModels.Subscriptions;
using InfrastructureLayer.Context;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Repositories;

public sealed class SubscriptionRepository(ApplicationDbContext context) : Repository(context), ISubscriptionRepository
{
    public Task<List<Plan>> GetPlans(bool onlyActive, CancellationToken token) =>
        Db.Plans.Where(plan => !onlyActive || plan.IsActive).OrderBy(plan => plan.DisplayOrder).ThenBy(plan => plan.Id).ToListAsync(token);

    public Task<Plan?> GetPlan(long id, CancellationToken token) => Db.Plans.SingleOrDefaultAsync(plan => plan.Id == id, token);
    public async Task AddPlan(Plan plan, CancellationToken token) => await Db.Plans.AddAsync(plan, token);
    public async Task AddOrder(Order order, CancellationToken token) => await Db.Orders.AddAsync(order, token);
    public Task<Order?> GetOrder(long id, CancellationToken token) => Db.Orders.SingleOrDefaultAsync(order => order.Id == id, token);

    private IQueryable<OrderViewModel> Orders => Db.Orders.OrderByDescending(order => order.Id)
        .Select(order => new OrderViewModel
        {
            Id = order.Id, UserId = order.UserId, UserFullName = order.User.FirstName + " " + order.User.LastName,
            UserPhoneNumber = order.User.PhoneNumber, PlanTitle = order.PlanTitle, Amount = order.Amount,
            RefId = order.RefId, Status = order.Status, CreatedDate = order.CreatedDate
        });

    public Task<List<OrderViewModel>> GetUserOrders(long userId, CancellationToken token) =>
        Orders.Where(order => order.UserId == userId).ToListAsync(token);

    public Task FilterOrders(PagingViewModel<OrderViewModel> filter, CancellationToken token)
    {
        var query = Orders;
        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(order => order.UserFullName.Contains(filter.Search)
                || order.UserPhoneNumber.Contains(filter.Search) || order.RefId == filter.Search);
        return Page(query, filter, token);
    }

    public Task<long> GetPaidAmount(DateTime since, CancellationToken token) =>
        Db.Orders.Where(order => order.Status == OrderStatus.Paid && order.PaidDate >= since).SumAsync(order => order.Amount, token);

    public async Task AddSubscription(Subscription subscription, CancellationToken token) =>
        await Db.Subscriptions.AddAsync(subscription, token);

    public Task<DateTime?> GetActiveUntil(long userId, CancellationToken token) =>
        Db.Subscriptions.Where(item => item.UserId == userId && item.EndDate > DateTime.UtcNow)
            .MaxAsync(item => (DateTime?)item.EndDate, token);

    public Task<int> GetActiveSubscribersCount(CancellationToken token) =>
        Db.Subscriptions.Where(item => item.StartDate <= DateTime.UtcNow && item.EndDate > DateTime.UtcNow)
            .Select(item => item.UserId).Distinct().CountAsync(token);

    public async Task<bool> Activate(long userId, int days, string title, Order? order, CancellationToken token)
    {
        await using var transaction = await Db.Database.BeginTransactionAsync(token);
        var start = await GetActiveUntil(userId, token) ?? DateTime.UtcNow;
        await AddSubscription(new Subscription
        {
            UserId = userId, Order = order, Title = title, StartDate = start, EndDate = start.AddDays(days)
        }, token);
        if (!await TrySaveChanges(token)) return false;
        await transaction.CommitAsync(token);
        return true;
    }
}
