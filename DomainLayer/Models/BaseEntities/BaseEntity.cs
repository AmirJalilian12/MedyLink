namespace DomainLayer.Models.BaseEntities
{
    public class BaseEntity
    {
        public long Id { get; set; }
        public bool IsDelete { get; set; }

        /// <summary>همیشه UTC؛ تبدیل به وقت ایران فقط هنگام نمایش.</summary>
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}
