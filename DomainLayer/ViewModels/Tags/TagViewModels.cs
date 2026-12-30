using System.ComponentModel.DataAnnotations;
using DomainLayer.ViewModels.Common;

namespace DomainLayer.ViewModels.Tags
{
    public class TagViewModel
    {
        public long Id { get; set; }
        public string Code { get; set; } = "";
        public string? Label { get; set; }
        public bool IsActive { get; set; }
        public int ScanCount { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? OwnerName { get; set; }
        public string? OwnerSlug { get; set; }
    }

    public class ClaimTagViewModel
    {
        [Display(Name = "کد روی کارت")]
        [Required(ErrorMessage = ErrorMessages.Required), MaxLength(12, ErrorMessage = ErrorMessages.MaxLength)]
        public string Code { get; set; } = "";
    }

    public class GenerateTagsViewModel
    {
        [Display(Name = "تعداد")]
        [Range(1, 500, ErrorMessage = "تعداد باید بین ۱ و ۵۰۰ باشد.")]
        public int Count { get; set; } = 10;

        [Display(Name = "نام سری"), MaxLength(80, ErrorMessage = ErrorMessages.MaxLength)]
        [Required(ErrorMessage = ErrorMessages.Required)]
        public string Label { get; set; } = "";
    }

    public enum ClaimTagResult { Success, NotFound, AlreadyClaimed }

    public enum ResolveTagStatus { NotFound, Unclaimed, Ready }

    public record ResolveTagResult(ResolveTagStatus Status, string? Slug = null);
}
