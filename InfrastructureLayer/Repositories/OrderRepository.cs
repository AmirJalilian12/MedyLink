using DomainLayer.Interfaces;
using DomainLayer.Models.Subscriptions;
using DomainLayer.ViewModels.Common;
using DomainLayer.ViewModels.Subscriptions;
using InfrastructureLayer.Context;
using Microsoft.EntityFrameworkCore;

namespace InfrastructureLayer.Repositories;

public sealed class OrderRepository(ApplicationDbContext context) : Repository(context), IOrderRepository
{
    public async Task AddOrder(Order order, CancellationToken token) => await Db.Orders.AddAsync(order, token);
    public Task<Order?> GetOrder(long id, CancellationToken token) => Db.Orders.SingleOrDefaultAsync(order => order.Id == id, token);

    private IQueryable<OrderViewModel> Orders => Db.Orders.OrderByDescending(order => order.Id)
        .Select(order => new OrderViewModel
        {
            TrackingCode = order.TrackingCode, DurationDays = order.Detail.DurationDays, PaidDate = order.PaidDate,
            Id = order.Id, UserId = order.UserId, UserFullName = order.User.FirstName + " " + order.User.LastName,
            UserPhoneNumber = order.User.PhoneNumber, PlanTitle = order.Detail.PlanTitle, Amount = order.Detail.Amount,
            RefId = order.RefId, Status = order.Status, CreatedDate = order.CreatedDate
        });

    public Task<List<OrderViewModel>> GetUserOrders(long userId, CancellationToken token) =>
        Orders.Where(order => order.UserId == userId).ToListAsync(token);

    public Task FilterOrders(PagingViewModel<OrderViewModel> filter, CancellationToken token)
    {
        var query = Orders;
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var code = filter.Search.Trim().ToUpperInvariant();
            query = query.Where(order => order.TrackingCode == code || order.UserFullName.Contains(filter.Search)
                || order.UserPhoneNumber.Contains(filter.Search) || order.RefId == filter.Search);
        }
        return Page(query, filter, token);
    }

    public Task<long> GetPaidAmount(DateTime since, CancellationToken token) =>
        Db.Orders.Where(order => order.Status == OrderStatus.Paid && order.PaidDate >= since).SumAsync(order => order.Detail.Amount, token);

    public Task<OrderViewModel?> Find(string trackingCode, long? ownerId, CancellationToken token) =>
        Orders.SingleOrDefaultAsync(order => order.TrackingCode == trackingCode &&
            (ownerId == null || order.UserId == ownerId), token);
}
