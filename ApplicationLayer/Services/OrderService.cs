using DomainLayer.Interfaces;
using DomainLayer.Models.Subscriptions;
using DomainLayer.ViewModels.Subscriptions;

namespace ApplicationLayer.Services;

public sealed class OrderService(IOrderRepository orders, ISubscriptionRepository subscriptions, IPaymentGateway gateway)
{
    public async Task<StartPaymentResult> Start(long userId, long planId, string origin, CancellationToken token)
    {
        var plan = await subscriptions.GetPlan(planId, token);
        if (plan is not { IsActive: true }) return new(false, null);
        var order = new Order
        {
            UserId = userId, PlanId = plan.Id,
            Detail = new OrderDetail { PlanTitle = plan.Title, DurationDays = plan.DurationDays, Amount = plan.Price }
        };
        await orders.AddOrder(order, token);
        await orders.SaveChanges(token);
        var result = await gateway.Request(order.Detail.Amount, $"{origin}/payment/return/{order.Id}", "مدکد - " + plan.Title, token);
        if (result.Success) order.Authority = result.Authority;
        else order.Status = OrderStatus.Failed;
        await orders.SaveChanges(token);
        return new(result.Success, result.RedirectUrl);
    }

    public async Task<VerifyPaymentResult> Verify(long id, string? authority, CancellationToken token)
    {
        var order = await orders.GetOrder(id, token);
        if (order == null || string.IsNullOrEmpty(authority) || order.Authority != authority)
            return VerifyPaymentResult.NotFound;
        if (order.Status == OrderStatus.Paid) return VerifyPaymentResult.AlreadyPaid;
        if (order.Status != OrderStatus.Pending) return VerifyPaymentResult.Failed;

        var result = await gateway.Verify(order.Detail.Amount, authority, token);
        if (result.Status == PaymentVerifyStatus.Unavailable) return VerifyPaymentResult.GatewayUnavailable;
        if (result.Status != PaymentVerifyStatus.Paid) return VerifyPaymentResult.Failed;

        order.Status = OrderStatus.Paid;
        order.RefId = result.RefId;
        order.PaidDate = DateTime.UtcNow;
        return await subscriptions.Activate(order.UserId, order.Detail.DurationDays, order.Detail.PlanTitle, order, token)
            ? VerifyPaymentResult.Success : VerifyPaymentResult.AlreadyPaid;
    }
}
