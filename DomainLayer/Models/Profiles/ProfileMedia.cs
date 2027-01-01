namespace DomainLayer.Models.Profiles;

public enum MediaKind { Audio, Video, Gallery }

public sealed class ProfileMedia
{
    public const int GalleryLimit = 8;

    public long ProfileId { get; set; }
    public MediaKind Kind { get; set; }
    public int Position { get; set; }
    public required string FileName { get; set; }
}
