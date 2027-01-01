using System.ComponentModel.DataAnnotations;
using DomainLayer.Models.Account;
using DomainLayer.Models.BaseEntities;

namespace DomainLayer.Models.Subscriptions
{
    public class Order : BaseEntity
    {
        public long UserId { get; set; }
        public User User { get; set; } = null!;
        public long PlanId { get; set; }
        public Plan Plan { get; set; } = null!;
        [MaxLength(19)] public string TrackingCode { get; private set; } = "ML-" + Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(8));
        public required OrderDetail Detail { get; init; }
        public OrderStatus Status { get; set; }
        [MaxLength(100)] public string? Authority { get; set; }
        [MaxLength(100)] public string? RefId { get; set; }
        public DateTime? PaidDate { get; set; }
        [Timestamp] public byte[] RowVersion { get; set; } = [];
    }

    public enum OrderStatus
    {
        [Display(Name = "در انتظار پرداخت")] Pending,
        [Display(Name = "پرداخت‌شده")] Paid,
        [Display(Name = "لغوشده")] Canceled,
        [Display(Name = "ناموفق")] Failed
    }
}
