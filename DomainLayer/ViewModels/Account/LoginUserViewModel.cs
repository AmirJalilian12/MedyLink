using System.ComponentModel.DataAnnotations;
using DomainLayer.ViewModels.Common;

namespace DomainLayer.ViewModels.Account
{
    public class LoginUserViewModel
    {
        [Display(Name = "شماره موبایل")]
        [Required(ErrorMessage = ErrorMessages.Required), RegularExpression(Patterns.Mobile, ErrorMessage = ErrorMessages.Mobile)]
        public string PhoneNumber { get; set; } = "";

        [Display(Name = "رمز عبور"), DataType(DataType.Password)]
        [Required(ErrorMessage = ErrorMessages.Required), MaxLength(100, ErrorMessage = ErrorMessages.MaxLength)]
        public string Password { get; set; } = "";

        [Display(Name = "مرا به خاطر بسپار")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }

    public enum LoginUserResult
    {
        NotFound,
        NotActive,
        Success,
        IsBlocked
    }
}
