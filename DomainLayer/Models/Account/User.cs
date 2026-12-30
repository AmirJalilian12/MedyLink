using System.ComponentModel.DataAnnotations;
using DomainLayer.Models.BaseEntities;
using DomainLayer.Models.Profiles;

namespace DomainLayer.Models.Account
{
    public class User : BaseEntity
    {
        [MaxLength(100)] public string FirstName { get; set; } = "";
        [MaxLength(100)] public string LastName { get; set; } = "";
        [MaxLength(11)] public string PhoneNumber { get; set; } = "";

        /// <summary>هش رمز عبور (هرگز متن ساده).</summary>
        [MaxLength(300)] public string Password { get; set; } = "";
        public bool IsBlocked { get; set; }

        /// <summary>هش کد پیامکی فعال‌سازی یا بازیابی رمز.</summary>
        [MaxLength(300)] public string? MobileActiveCode { get; set; }
        public DateTime? MobileActiveCodeSentAt { get; set; }
        public int MobileActiveCodeTries { get; set; }
        public bool IsMobileActive { get; set; }

        /// <summary>با تغییر رمز، نقش یا وضعیت مسدودی عوض می‌شود تا کوکی‌های قبلی باطل شوند.</summary>
        [MaxLength(32)] public string SecurityStamp { get; set; } = Guid.NewGuid().ToString("N");

        public Profile? Profile { get; set; }
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}
