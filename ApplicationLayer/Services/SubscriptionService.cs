using DomainLayer.Interfaces;
using DomainLayer.Models.Subscriptions;
using DomainLayer.ViewModels.Subscriptions;

namespace ApplicationLayer.Services;

public sealed class SubscriptionService(ISubscriptionRepository subscriptions)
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
}
