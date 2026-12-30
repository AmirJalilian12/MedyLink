using System.ComponentModel.DataAnnotations;
using DomainLayer.Models.BaseEntities;

namespace DomainLayer.Models.Profiles
{
    public class Workplace : BaseEntity
    {
        public long ProfileId { get; set; }
        public Profile Profile { get; set; } = null!;
        [MaxLength(150)] public string Name { get; set; } = "";
        [MaxLength(500)] public string? Address { get; set; }
        [MaxLength(20)] public string? Phone { get; set; }
        [MaxLength(300)] public string? WorkingHours { get; set; }
        [MaxLength(500)] public string? MapUrl { get; set; }
    }
}
