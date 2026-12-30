using System.ComponentModel.DataAnnotations;
using DomainLayer.Models.Profiles;
using DomainLayer.ViewModels.Common;

namespace DomainLayer.ViewModels.Profiles
{
    public class ContactLinkViewModel
    {
        public long Id { get; set; }

        [Display(Name = "نوع")]
        public ContactType Type { get; set; }

        [Display(Name = "عنوان دلخواه"), MaxLength(80, ErrorMessage = ErrorMessages.MaxLength)]
        public string? Title { get; set; }

        [Display(Name = "شماره، شناسه یا نشانی")]
        [Required(ErrorMessage = ErrorMessages.Required), MaxLength(300, ErrorMessage = ErrorMessages.MaxLength)]
        public string Value { get; set; } = "";

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; }
    }

    public class WorkplaceViewModel
    {
        public long Id { get; set; }

        [Display(Name = "نام مرکز")]
        [Required(ErrorMessage = ErrorMessages.Required), MaxLength(150, ErrorMessage = ErrorMessages.MaxLength)]
        public string Name { get; set; } = "";

        [Display(Name = "نشانی"), MaxLength(500, ErrorMessage = ErrorMessages.MaxLength)]
        public string? Address { get; set; }

        [Display(Name = "تلفن"), MaxLength(20, ErrorMessage = ErrorMessages.MaxLength)]
        public string? Phone { get; set; }

        [Display(Name = "روزها و ساعت حضور"), MaxLength(300, ErrorMessage = ErrorMessages.MaxLength)]
        public string? WorkingHours { get; set; }

        [Display(Name = "پیوند نقشه"), MaxLength(500, ErrorMessage = ErrorMessages.MaxLength)]
        public string? MapUrl { get; set; }
    }

    public enum SaveItemResult { Success, NotFound, InvalidValue, LimitReached }
}
