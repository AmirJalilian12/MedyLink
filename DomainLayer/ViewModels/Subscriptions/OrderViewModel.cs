using DomainLayer.Models.Subscriptions;

namespace DomainLayer.ViewModels.Subscriptions;

public class OrderViewModel
{
    public string TrackingCode { get; set; } = "";
    public int DurationDays { get; set; }
    public DateTime? PaidDate { get; set; }
    public long UserId { get; set; }
    public long Id { get; set; }
    public string UserFullName { get; set; } = "";
    public string UserPhoneNumber { get; set; } = "";
    public string PlanTitle { get; set; } = "";
    public long Amount { get; set; }
    public OrderStatus Status { get; set; }
    public string? RefId { get; set; }
    public DateTime CreatedDate { get; set; }
}
