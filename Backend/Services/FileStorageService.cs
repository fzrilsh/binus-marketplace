namespace BinusMarketplace.Api.Services;

public class FileStorageService
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg",
        ".jpeg",
        ".png"
    };

    private readonly IWebHostEnvironment _env;

    public FileStorageService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public static bool IsAllowedImage(IFormFile file)
    {
        var ext = Path.GetExtension(file.FileName);
        return !string.IsNullOrWhiteSpace(ext) && AllowedExtensions.Contains(ext);
    }

    public async Task<string> SaveProductImageAsync(IFormFile file, CancellationToken cancellationToken)
    {
        return await SaveFileAsync(file, "products", cancellationToken);
    }

    public async Task<string> SaveAvatarImageAsync(IFormFile file, CancellationToken cancellationToken)
    {
        return await SaveFileAsync(file, "avatars", cancellationToken);
    }

    public void DeleteUploadIfLocal(string? relativeUrl)
    {
        if (string.IsNullOrWhiteSpace(relativeUrl) || !relativeUrl.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var trimmed = relativeUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(GetWebRootPath(), trimmed);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }
    }

    private async Task<string> SaveFileAsync(IFormFile file, string folder, CancellationToken cancellationToken)
    {
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext))
        {
            throw new ValidationException("Format file hanya diperbolehkan .jpg, .jpeg, atau .png.");
        }

        var root = GetWebRootPath();
        var dir = Path.Combine(root, "uploads", folder);
        Directory.CreateDirectory(dir);

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var fullPath = Path.Combine(dir, fileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream, cancellationToken);

        return $"/uploads/{folder}/{fileName}";
    }

    private string GetWebRootPath()
    {
        if (!string.IsNullOrWhiteSpace(_env.WebRootPath))
        {
            return _env.WebRootPath;
        }

        return Path.Combine(_env.ContentRootPath, "wwwroot");
    }
}
