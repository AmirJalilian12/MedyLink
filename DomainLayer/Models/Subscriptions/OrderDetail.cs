using System.ComponentModel.DataAnnotations;

namespace DomainLayer.Models.Subscriptions;

public sealed class OrderDetail
{
    [MaxLength(100)] public string PlanTitle { get; init; } = "";
    public int DurationDays { get; init; }
    public long Amount { get; init; }
}
