using System.ComponentModel.DataAnnotations;
using DomainLayer.Models.Account;
using DomainLayer.Models.BaseEntities;

namespace DomainLayer.Models.Profiles
{
    public class Profile : BaseEntity
    {
        public long UserId { get; set; }
        public User User { get; set; } = null!;

        /// <summary>نشانی صفحه: /p/{Slug}</summary>
        [MaxLength(40)] public string Slug { get; set; } = "";
        [MaxLength(150)] public string DisplayName { get; set; } = "";
        public ProfessionType Profession { get; set; }
        [MaxLength(150)] public string? Specialty { get; set; }
        [MaxLength(20)] public string? MedicalCouncilNumber { get; set; }
        [MaxLength(2000)] public string? Bio { get; set; }
        [MaxLength(300)] public string? Website { get; set; }
        [MaxLength(100)] public string? Avatar { get; set; }
        public bool IsPublished { get; set; }

        /// <summary>هویت حرفه‌ای توسط ادمین یا اپراتور تأیید شده است.</summary>
        public bool IsVerified { get; set; }

        public ICollection<ContactLink> ContactLinks { get; set; } = new List<ContactLink>();
        public ICollection<Workplace> Workplaces { get; set; } = new List<Workplace>();
        public ICollection<Tag> Tags { get; set; } = new List<Tag>();
        public ICollection<ProfileMedia> Media { get; set; } = new List<ProfileMedia>();
    }

    public enum ProfessionType
    {
        [Display(Name = "پزشک")] Physician,
        [Display(Name = "دندان‌پزشک")] Dentist,
        [Display(Name = "داروساز")] Pharmacist,
        [Display(Name = "پرستار")] Nurse,
        [Display(Name = "ماما")] Midwife,
        [Display(Name = "روان‌شناس")] Psychologist,
        [Display(Name = "فیزیوتراپیست")] Physiotherapist,
        [Display(Name = "کارشناس تغذیه")] Nutritionist,
        [Display(Name = "کارشناس آزمایشگاه")] LabSpecialist,
        [Display(Name = "کارشناس تصویربرداری")] Radiographer,
        [Display(Name = "فوریت‌های پزشکی")] Paramedic,
        [Display(Name = "سایر کادر درمان")] Other
    }
}
