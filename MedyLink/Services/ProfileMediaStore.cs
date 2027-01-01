using DomainLayer.Interfaces;
using DomainLayer.Models.Profiles;

namespace MedyLink.Services;

public sealed class ProfileMediaStore(SiteSettings site, IProfileRepository profiles, ILogger<ProfileMediaStore> logger)
{
    private readonly string directory = Path.Combine(site.DataDirectory, "media");

    public string FilePath(string fileName) => Path.Combine(directory, Path.GetFileName(fileName));

    public static string? ContentType(string fileName) => Path.GetExtension(fileName) switch
    {
        ".jpg" => "image/jpeg",
        ".png" => "image/png",
        ".webp" => "image/webp",
        ".mp3" => "audio/mpeg",
        ".wav" => "audio/wav",
        ".m4a" => "audio/mp4",
        ".mp4" => "video/mp4",
        ".webm" => "video/webm",
        _ => null
    };

    private static bool MatchesHeader(string extension, ReadOnlySpan<byte> header) => extension switch
    {
        ".jpg" => header is [255, 216, 255, ..],
        ".png" => header is [137, 80, 78, 71, 13, 10, 26, 10, ..] && header[12..].StartsWith("IHDR"u8),
        ".webp" => header.StartsWith("RIFF"u8) && header[8..].StartsWith("WEBP"u8),
        ".mp3" => header.StartsWith("ID3"u8) || (header[0] == 255 && (header[1] & 0xe6) == 0xe2),
        ".wav" => header.StartsWith("RIFF"u8) && header[8..].StartsWith("WAVE"u8),
        ".m4a" or ".mp4" => header[4..].StartsWith("ftyp"u8) &&
            (header[8..].StartsWith("isom"u8) || header[8..].StartsWith("mp4"u8) ||
             header[8..].StartsWith("iso"u8) || header[8..].StartsWith(extension == ".m4a" ? "M4A "u8 : "avc1"u8)),
        ".webm" => header is [26, 69, 223, 163, ..] && header.IndexOf("webm"u8) >= 0,
        _ => false
    };

    public async Task<string?> Upload(Profile profile, MediaKind kind, List<IFormFile> files, CancellationToken token)
    {
        var (type, maxMb) = kind switch
        {
            MediaKind.Audio => ("audio/", 8),
            MediaKind.Video => ("video/", 24),
            MediaKind.Gallery => ("image/", 3),
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
        var current = profile.Media.Where(item => item.Kind == kind).ToList();
        var gallery = kind == MediaKind.Gallery;
        if (files.Count == 0) return "ابتدا فایل را انتخاب کنید.";
        if (!gallery && files.Count != 1) return "برای معرفی فقط یک فایل انتخاب کنید.";
        if (gallery && current.Count + files.Count > ProfileMedia.GalleryLimit)
            return "گالری حداکثر ۸ تصویر می‌پذیرد. تعداد تصاویر انتخابی را کم کنید.";

        var uploads = new List<(IFormFile File, string Name)>();
        foreach (var file in files)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (extension == ".jpeg") extension = ".jpg";
            if (file.Length < 32 || file.Length > maxMb * 1024 * 1024 ||
                ContentType(extension)?.StartsWith(type, StringComparison.Ordinal) != true)
                return "نوع یا حجم فایل مجاز نیست. راهنمای زیر عنوان را بررسی کنید.";
            var header = new byte[Math.Min(128, file.Length)];
            await using var input = file.OpenReadStream();
            await input.ReadExactlyAsync(header, token);
            if (!MatchesHeader(extension, header)) return "محتوای فایل با فرمت انتخابی مطابقت ندارد.";
            uploads.Add((file, Guid.NewGuid().ToString("N") + extension));
        }

        Directory.CreateDirectory(directory);
        string? replaced = null;
        try
        {
            foreach (var upload in uploads)
            {
                await using var output = new FileStream(FilePath(upload.Name), FileMode.CreateNew, FileAccess.Write,
                    FileShare.None, 81920, useAsync: true);
                await upload.File.CopyToAsync(output, token);
                if (!gallery && current.Count > 0)
                {
                    replaced = current[0].FileName;
                    current[0].FileName = upload.Name;
                }
                else
                {
                    var position = Enumerable.Range(0, ProfileMedia.GalleryLimit)
                        .First(index => current.All(item => item.Position != index));
                    var media = new ProfileMedia { Kind = kind, Position = position, FileName = upload.Name };
                    profile.Media.Add(media);
                    current.Add(media);
                }
            }
            await profiles.SaveChanges(token);
        }
        catch
        {
            foreach (var upload in uploads) DeleteFile(upload.Name);
            throw;
        }
        if (replaced != null) DeleteFile(replaced);
        return null;
    }

    public async Task<bool> Remove(Profile profile, string fileName, CancellationToken token)
    {
        var media = profile.Media.SingleOrDefault(item => item.FileName == fileName);
        if (media == null) return false;
        profile.Media.Remove(media);
        await profiles.SaveChanges(token);
        DeleteFile(media.FileName);
        return true;
    }

    private void DeleteFile(string name)
    {
        try { File.Delete(FilePath(name)); }
        catch (IOException error) { logger.LogWarning(error, "Could not delete old profile media."); }
    }
}
