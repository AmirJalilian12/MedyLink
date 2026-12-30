namespace DomainLayer.ViewModels.Common
{
    public class PagingViewModel<T> : IPaging
    {
        public string? Search { get; set; }
        public int PageId { get; set; } = 1;
        public int TakeEntity { get; } = 20;
        public int AllEntitiesCount { get; set; }
        public int PageCount => Math.Max(1, (int)Math.Ceiling(AllEntitiesCount / (double)TakeEntity));
        public List<T> Entities { get; set; } = [];
    }

    public interface IPaging
    {
        string? Search { get; }
        int PageId { get; }
        int PageCount { get; }
    }

    public static class ErrorMessages
    {
        public const string Required = "{0} را وارد کنید.";
        public const string MaxLength = "{0} نباید بیشتر از {1} نویسه باشد.";
        public const string Mobile = "شماره موبایل باید ۱۱ رقم باشد و با ۰۹ شروع شود.";
        public const string PasswordLength = "رمز عبور باید دست‌کم {1} نویسه باشد.";
        public const string PasswordCompare = "رمز عبور با تکرار آن یکسان نیست.";
    }

    public static class Patterns
    {
        // ارقام فارسی و عربی هم پذیرفته و در سرویس به لاتین تبدیل می‌شوند
        public const string Mobile = "^[0۰٠][9۹٩][0-9۰-۹٠-٩]{9}$";
        public const string Code = "^[0-9۰-۹٠-٩]{6}$";
        public const string Slug = "^[a-zA-Z0-9][a-zA-Z0-9\\-]{1,38}[a-zA-Z0-9]$";
    }
}
