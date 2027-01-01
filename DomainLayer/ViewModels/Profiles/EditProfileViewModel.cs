using System.ComponentModel.DataAnnotations;
using DomainLayer.Models.Profiles;
using DomainLayer.ViewModels.Common;

namespace DomainLayer.ViewModels.Profiles
{
    public class EditProfileViewModel
    {
        [Display(Name = "نام نمایشی")]
        [Required(ErrorMessage = ErrorMessages.Required), MaxLength(150, ErrorMessage = ErrorMessages.MaxLength)]
        public string DisplayName { get; set; } = "";

        [Display(Name = "نشانی صفحه")]
        [Required(ErrorMessage = ErrorMessages.Required)]
        [RegularExpression(Patterns.Slug, ErrorMessage = "نشانی باید ۳ تا ۴۰ نویسه و فقط شامل حروف انگلیسی، رقم و خط تیره باشد.")]
        public string Slug { get; set; } = "";

        [Display(Name = "حرفه")]
        public ProfessionType Profession { get; set; }

        [Display(Name = "تخصص یا سمت"), MaxLength(150, ErrorMessage = ErrorMessages.MaxLength)]
        public string? Specialty { get; set; }

        [Display(Name = "شماره نظام پزشکی یا پرستاری"), MaxLength(20, ErrorMessage = ErrorMessages.MaxLength)]
        public string? MedicalCouncilNumber { get; set; }

        [Display(Name = "درباره من"), MaxLength(2000, ErrorMessage = ErrorMessages.MaxLength)]
        public string? Bio { get; set; }

        [Display(Name = "وب‌سایت شخصی"), MaxLength(300, ErrorMessage = ErrorMessages.MaxLength)]
        public string? Website { get; set; }

        [Display(Name = "صفحه برای همه قابل مشاهده باشد")]
        public bool IsPublished { get; set; }

        // فقط نمایشی؛ در کنترلر از پایگاه داده پر می‌شود
        public string? Avatar { get; set; }
        public bool IsVerified { get; set; }
    }

    public enum EditProfileResult { Success, SlugExist, InvalidWebsite, IdentityReset }
}
