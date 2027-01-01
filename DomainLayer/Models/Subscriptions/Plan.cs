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
}
