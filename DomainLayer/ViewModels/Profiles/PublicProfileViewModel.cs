using DomainLayer.Models.Profiles;

namespace DomainLayer.ViewModels.Profiles
{
    public record ProfileMediaViewModel(MediaKind Kind, string FileName);

    public class PublicProfileViewModel
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string Slug { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public ProfessionType Profession { get; set; }
        public string? Specialty { get; set; }
        public string? MedicalCouncilNumber { get; set; }
        public string? Bio { get; set; }
        public string? Website { get; set; }
        public string? Avatar { get; set; }
        public List<ProfileMediaViewModel> Media { get; set; } = [];
        public bool IsVerified { get; set; }
        /// <summary>منتشرشده، دارای اشتراک فعال و متعلق به کاربر غیرمسدود</summary>
        public bool IsVisible { get; set; }
        public List<ContactLinkViewModel> ContactLinks { get; set; } = [];
        public List<WorkplaceViewModel> Workplaces { get; set; } = [];
    }

    public class UserDashboardViewModel
    {
        public List<Tags.TagViewModel> Cards { get; set; } = [];
        public string DisplayName { get; set; } = "";
        public string Slug { get; set; } = "";
        public bool IsPublished { get; set; }
        public bool HasContact { get; set; }
        public DateTime? ActiveUntil { get; set; }
        public Dictionary<VisitSource, int> Visits { get; set; } = [];
    }
}
