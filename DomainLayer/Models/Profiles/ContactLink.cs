using System.ComponentModel.DataAnnotations;
using DomainLayer.Models.BaseEntities;

namespace DomainLayer.Models.Profiles
{
    public class ContactLink : BaseEntity
    {
        public long ProfileId { get; set; }
        public Profile Profile { get; set; } = null!;
        public ContactType Type { get; set; }
        [MaxLength(80)] public string? Title { get; set; }
        [MaxLength(300)] public string Value { get; set; } = "";
        public int DisplayOrder { get; set; }
    }

    public enum ContactType
    {
        [Display(Name = "تلفن همراه")] Mobile,
        [Display(Name = "تلفن ثابت")] Phone,
        [Display(Name = "ایمیل")] Email,
        [Display(Name = "واتساپ")] WhatsApp,
        [Display(Name = "تلگرام")] Telegram,
        [Display(Name = "اینستاگرام")] Instagram,
        [Display(Name = "ایتا")] Eitaa,
        [Display(Name = "بله")] Bale,
        [Display(Name = "لینکدین")] LinkedIn,
        [Display(Name = "نوبت‌دهی اینترنتی")] Booking,
        [Display(Name = "پیوند دیگر")] Link
    }
}
