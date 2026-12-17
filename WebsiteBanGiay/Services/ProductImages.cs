namespace WebsiteBanGiay.Services;

public class ProductImages(IWebHostEnvironment environment, ILogger<ProductImages> logger)
{
    public const int MaxBytes = 2 * 1024 * 1024;
    private const string UploadDirectory = "images/products/uploads";
    private const string UrlPrefix = "/" + UploadDirectory + "/";

    public static string ContentPath(string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
            return "~/images/product-placeholder.svg";
        if (imageUrl.StartsWith("/images/", StringComparison.OrdinalIgnoreCase))
            return "~" + imageUrl;
        if (imageUrl.StartsWith("images/", StringComparison.OrdinalIgnoreCase))
            return "~/" + imageUrl;

        return imageUrl;
    }

    public async Task<string?> SaveAsync(IFormFile image)
    {
        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        if (image.Length is < 8 or > MaxBytes || extension is not (".jpg" or ".jpeg" or ".png"))
            return null;

        await using var input = image.OpenReadStream();
        var header = new byte[8];
        await input.ReadExactlyAsync(header);
        var valid = extension == ".png"
            ? header.SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })
            : header[0] == 0xff && header[1] == 0xd8 && header[2] == 0xff;
        if (!valid)
            return null;

        input.Position = 0;
        var url = UrlPrefix + Guid.NewGuid().ToString("N") + extension;
        var path = LocalPath(url);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        try
        {
            await using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            await input.CopyToAsync(output);
        }
        catch
        {
            Remove(url);
            throw;
        }
        return url;
    }

    public void Remove(string? url)
    {
        if (url is null || !url.StartsWith(UrlPrefix, StringComparison.Ordinal) ||
            !Guid.TryParseExact(Path.GetFileNameWithoutExtension(url), "N", out _))
            return;

        try
        {
            File.Delete(LocalPath(url));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Không thể xóa ảnh sản phẩm {ImageUrl}.", url);
        }
    }

    private string LocalPath(string url) =>
        Path.Combine(environment.WebRootPath, UploadDirectory, Path.GetFileName(url));
}
