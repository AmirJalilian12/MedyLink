using System.ComponentModel.DataAnnotations;
using DomainLayer.Models.Account;
using DomainLayer.Models.BaseEntities;

namespace DomainLayer.Models.Subscriptions
{
    public class Plan : BaseEntity
    {
        [MaxLength(100)] public string Title { get; set; } = "";
        [MaxLength(500)] public string? Description { get; set; }
        /// <summary>تومان</summary>
        public long Price { get; set; }
        public int DurationDays { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class Subscription : BaseEntity
    {
        public long UserId { get; set; }
        public User User { get; set; } = null!;
        /// <summary>خالی یعنی اشتراک را ادمین دستی داده است.</summary>
        public long? OrderId { get; set; }
        public Order? Order { get; set; }
        [MaxLength(100)] public string Title { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    /// <summary>مشخصات پلن هنگام خرید کپی می‌شود تا ویرایش بعدی پلن روی سفارش اثر نگذارد.</summary>
    public class Order : BaseEntity
    {
        public long UserId { get; set; }
        public User User { get; set; } = null!;
        public long PlanId { get; set; }
        public Plan Plan { get; set; } = null!;
        [MaxLength(100)] public string PlanTitle { get; set; } = "";
        public int DurationDays { get; set; }
        public long Amount { get; set; }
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
