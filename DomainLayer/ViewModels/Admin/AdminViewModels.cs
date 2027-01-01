using System.ComponentModel.DataAnnotations;

namespace DomainLayer.ViewModels.Admin
{
    public class AdminDashboardViewModel
    {
        public int UsersCount { get; set; }
        public int ActiveSubscriptionsCount { get; set; }
        public int WaitingVerificationCount { get; set; }
        public long PaidLast30Days { get; set; }
    }

    public class UserListItemViewModel
    {
        public long Id { get; set; }
        public string FullName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string? Specialty { get; set; }
        public bool IsBlocked { get; set; }
        public bool IsMobileActive { get; set; }
        public bool IsVerified { get; set; }
        public DateTime? ActiveUntil { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class UserDetailViewModel : UserListItemViewModel
    {
        public string? Slug { get; set; }
        public string? DisplayName { get; set; }
        public string? MedicalCouncilNumber { get; set; }
        public List<long> SelectedRoles { get; set; } = [];
        public List<RoleViewModel> Roles { get; set; } = [];
    }

    public class RoleViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; } = "";
        public string Title { get; set; } = "";
    }

    public class GrantSubscriptionViewModel
    {
        public long UserId { get; set; }

        [Display(Name = "تعداد روز")]
        [Range(1, 3650, ErrorMessage = "تعداد روز باید بین ۱ و ۳۶۵۰ باشد.")]
        public int Days { get; set; } = 30;
    }

    public enum AdminActionResult { Success, NotFound, SelfForbidden }
    public enum AdminUpdateResult
    {
        Success,
        UserNotFound,
        NotAllowedOnSelf,
        NotAllowedByRole,
        ProfileMissing,
        MedicalCouncilNumberMissing,
        UnknownOperation
    }
}
