using System.ComponentModel.DataAnnotations;
using DomainLayer.ViewModels.Common;

namespace DomainLayer.ViewModels.Account
{
    public class ActiveMobileViewModel
    {
        [Display(Name = "کد تأیید")]
        [Required(ErrorMessage = ErrorMessages.Required), RegularExpression(Patterns.Code, ErrorMessage = "کد تأیید ۶ رقم است.")]
        public string Code { get; set; } = "";
    }

    public class ForgotPasswordViewModel
    {
        [Display(Name = "شماره موبایل")]
        [Required(ErrorMessage = ErrorMessages.Required), RegularExpression(Patterns.Mobile, ErrorMessage = ErrorMessages.Mobile)]
        public string PhoneNumber { get; set; } = "";
    }

    public class ResetPasswordViewModel : ActiveMobileViewModel
    {
        [Display(Name = "رمز عبور جدید"), DataType(DataType.Password)]
        [Required(ErrorMessage = ErrorMessages.Required), MinLength(8, ErrorMessage = ErrorMessages.PasswordLength), MaxLength(100, ErrorMessage = ErrorMessages.MaxLength)]
        public string Password { get; set; } = "";

        [Display(Name = "تکرار رمز عبور"), DataType(DataType.Password)]
        [Required(ErrorMessage = ErrorMessages.Required), Compare(nameof(Password), ErrorMessage = ErrorMessages.PasswordCompare)]
        public string ConfirmPassword { get; set; } = "";
    }

    public enum SendCodeResult { Success, TooSoon, NotFound, SmsFailed }

    public enum VerifyCodeResult { Success, Invalid, Expired }
}
