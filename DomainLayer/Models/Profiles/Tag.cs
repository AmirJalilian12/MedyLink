using System.ComponentModel.DataAnnotations;
using DomainLayer.Models.BaseEntities;

namespace DomainLayer.Models.Profiles
{
    /// <summary>
    /// کارت NFC یا QR. نشانی /t/{Code} ثابت می‌ماند، بنابراین تغییر نشانی صفحه کارت چاپ‌شده را از کار نمی‌اندازد.
    /// کارت بدون Profile «خام» است و عضو می‌تواند آن را به نام خود فعال کند.
    /// </summary>
    public class Tag : BaseEntity
    {
        [MaxLength(12)] public string Code { get; set; } = "";
        [MaxLength(80)] public string? Label { get; set; }
        public long? ProfileId { get; set; }
        public Profile? Profile { get; set; }
        public bool IsActive { get; set; } = true;
        public int ScanCount { get; set; }
        [Timestamp] public byte[] RowVersion { get; set; } = [];
    }

    public class ProfileVisit : BaseEntity
    {
        public long ProfileId { get; set; }
        public Profile Profile { get; set; } = null!;
        public VisitSource Source { get; set; }
    }

    public enum VisitSource
    {
        [Display(Name = "پیوند مستقیم")] Direct,
        [Display(Name = "NFC")] Nfc,
        [Display(Name = "QR")] Qr
    }
}
