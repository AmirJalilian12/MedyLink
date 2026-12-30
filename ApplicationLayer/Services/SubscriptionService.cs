using DomainLayer.Interfaces;
using DomainLayer.Models.Subscriptions;
using DomainLayer.ViewModels.Subscriptions;

namespace ApplicationLayer.Services;

public sealed class SubscriptionService(ISubscriptionRepository subscriptions, IPaymentGateway gateway)
{
    public static PlanViewModel Map(Plan plan) => new()
    {
        Id = plan.Id, Title = plan.Title, Price = plan.Price, Description = plan.Description,
        DurationDays = plan.DurationDays, IsActive = plan.IsActive, DisplayOrder = plan.DisplayOrder
    };

    public async Task<List<PlanViewModel>> Plans(CancellationToken token, bool active = true) =>
        (await subscriptions.GetPlans(active, token)).Select(Map).ToList();

    public async Task<bool> SavePlan(PlanViewModel model, CancellationToken token)
    {
        var plan = model.Id == 0 ? new Plan() : await subscriptions.GetPlan(model.Id, token);
        if (plan == null) return false;
        plan.Title = model.Title;
        plan.Price = model.Price;
        plan.DurationDays = model.DurationDays;
        plan.Description = model.Description;
        plan.DisplayOrder = model.DisplayOrder;
        plan.IsActive = model.IsActive;
        if (model.Id == 0) await subscriptions.AddPlan(plan, token);
        await subscriptions.SaveChanges(token);
        return true;
    }

    public async Task<StartPaymentResult> Start(long userId, long planId, string origin, CancellationToken token)
    {
        var plan = await subscriptions.GetPlan(planId, token);
        if (plan is not { IsActive: true }) return new(false, null);
        var order = new Order
        {
            UserId = userId, PlanId = plan.Id, Amount = plan.Price,
            PlanTitle = plan.Title, DurationDays = plan.DurationDays
        };
        await subscriptions.AddOrder(order, token);
        await subscriptions.SaveChanges(token);
        var result = await gateway.Request(order.Amount, $"{origin}/payment/return/{order.Id}", "مدی‌لینک - " + plan.Title, token);
        if (result.Success) order.Authority = result.Authority;
        else order.Status = OrderStatus.Failed;
        await subscriptions.SaveChanges(token);
        return new(result.Success, result.RedirectUrl);
    }

    public async Task<VerifyPaymentResult> Verify(long id, string? authority, CancellationToken token)
    {
        var order = await subscriptions.GetOrder(id, token);
        if (order == null || string.IsNullOrEmpty(authority) || order.Authority != authority)
            return VerifyPaymentResult.NotFound;
        if (order.Status == OrderStatus.Paid) return VerifyPaymentResult.AlreadyPaid;
        if (order.Status != OrderStatus.Pending) return VerifyPaymentResult.Failed;

        var result = await gateway.Verify(order.Amount, authority, token);
        if (result.Status == PaymentVerifyStatus.Unavailable) return VerifyPaymentResult.GatewayUnavailable;
        if (result.Status != PaymentVerifyStatus.Paid) return VerifyPaymentResult.Failed;

        order.Status = OrderStatus.Paid;
        order.RefId = result.RefId;
        order.PaidDate = DateTime.UtcNow;
        return await subscriptions.Activate(order.UserId, order.DurationDays, order.PlanTitle, order, token)
            ? VerifyPaymentResult.Success : VerifyPaymentResult.AlreadyPaid;
    }
}
