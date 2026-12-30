using System.ComponentModel.DataAnnotations;
using DomainLayer.Models.BaseEntities;

namespace DomainLayer.Models.Account
{
    public class Role : BaseEntity
    {
        [MaxLength(50)] public string Name { get; set; } = "";
        [MaxLength(100)] public string Title { get; set; } = "";
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }

    public class UserRole : BaseEntity
    {
        public long UserId { get; set; }
        public User User { get; set; } = null!;
        public long RoleId { get; set; }
        public Role Role { get; set; } = null!;
    }

    public static class RoleNames
    {
        /// <summary>دسترسی کامل</summary>
        public const string Admin = "Admin";
        /// <summary>کاربران، تأیید هویت حرفه‌ای و کارت‌ها؛ بدون امور مالی و نقش‌ها</summary>
        public const string Operator = "Operator";
        /// <summary>عضو کادر درمان</summary>
        public const string Member = "Member";

        public const string Staff = Admin + "," + Operator;
    }
}
