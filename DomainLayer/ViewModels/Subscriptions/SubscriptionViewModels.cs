using System.ComponentModel.DataAnnotations;
using DomainLayer.Models.Subscriptions;
using DomainLayer.ViewModels.Common;

namespace DomainLayer.ViewModels.Subscriptions
{
    public class PlanViewModel
    {
        public long Id { get; set; }

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = ErrorMessages.Required), MaxLength(100, ErrorMessage = ErrorMessages.MaxLength)]
        public string Title { get; set; } = "";

        [Display(Name = "توضیح"), MaxLength(500, ErrorMessage = ErrorMessages.MaxLength)]
        public string? Description { get; set; }

        [Display(Name = "قیمت (تومان)")]
        [Range(1000, 1_000_000_000, ErrorMessage = "قیمت باید بین ۱٬۰۰۰ و ۱٬۰۰۰٬۰۰۰٬۰۰۰ تومان باشد.")]
        public long Price { get; set; }

        [Display(Name = "مدت (روز)")]
        [Range(1, 3650, ErrorMessage = "مدت باید بین ۱ و ۳۶۵۰ روز باشد.")]
        public int DurationDays { get; set; } = 365;

        [Display(Name = "ترتیب نمایش")]
        public int DisplayOrder { get; set; }

        [Display(Name = "قابل خرید")]
        public bool IsActive { get; set; } = true;
    }

    public class OrderViewModel
    {
        public long UserId { get; set; }
        public long Id { get; set; }
        public string UserFullName { get; set; } = "";
        public string UserPhoneNumber { get; set; } = "";
        public string PlanTitle { get; set; } = "";
        public long Amount { get; set; }
        public OrderStatus Status { get; set; }
        public string? RefId { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class UserSubscriptionViewModel
    {
        public DateTime? ActiveUntil { get; set; }
        public List<PlanViewModel> Plans { get; set; } = [];
        public List<OrderViewModel> Orders { get; set; } = [];
    }

    public class HomeViewModel
    {
        public List<PlanViewModel> Plans { get; set; } = [];
        public string? SampleSlug { get; set; }
    }

    public record StartPaymentResult(bool Success, string? RedirectUrl);

    public enum VerifyPaymentResult { Success, AlreadyPaid, Canceled, Failed, GatewayUnavailable, NotFound }
}
