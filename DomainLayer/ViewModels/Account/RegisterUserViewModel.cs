using System.ComponentModel.DataAnnotations;
using DomainLayer.Models.Profiles;
using DomainLayer.ViewModels.Common;

namespace DomainLayer.ViewModels.Account
{
    public class RegisterUserViewModel
    {
        [Display(Name = "نام")]
        [Required(ErrorMessage = ErrorMessages.Required), MaxLength(70, ErrorMessage = ErrorMessages.MaxLength)]
        public string FirstName { get; set; } = "";

        [Display(Name = "نام خانوادگی")]
        [Required(ErrorMessage = ErrorMessages.Required), MaxLength(70, ErrorMessage = ErrorMessages.MaxLength)]
        public string LastName { get; set; } = "";

        [Display(Name = "حرفه")]
        public ProfessionType Profession { get; set; }

        [Display(Name = "شماره موبایل")]
        [Required(ErrorMessage = ErrorMessages.Required), RegularExpression(Patterns.Mobile, ErrorMessage = ErrorMessages.Mobile)]
        public string PhoneNumber { get; set; } = "";

        [Display(Name = "رمز عبور"), DataType(DataType.Password)]
        [Required(ErrorMessage = ErrorMessages.Required), MinLength(8, ErrorMessage = ErrorMessages.PasswordLength), MaxLength(100, ErrorMessage = ErrorMessages.MaxLength)]
        public string Password { get; set; } = "";

        [Display(Name = "تکرار رمز عبور"), DataType(DataType.Password)]
        [Required(ErrorMessage = ErrorMessages.Required), Compare(nameof(Password), ErrorMessage = ErrorMessages.PasswordCompare)]
        public string ConfirmPassword { get; set; } = "";
    }

    public enum RegisterUserResult
    {
        MobileExist,
        SmsFailed,
        Success
    }
}
