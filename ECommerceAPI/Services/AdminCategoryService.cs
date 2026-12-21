using ECommerceAPI.Data;
using ECommerceAPI.DTOs;
using ECommerceAPI.Exceptions;
using ECommerceAPI.Models;
using ECommerceAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;
namespace ECommerceAPI.Services;

public class AdminCategoryService : IAdminCategoryService
{
    private readonly AppDbContext _context;
    private readonly IMemoryCache _cache;
private readonly IWebHostEnvironment _environment;
private readonly IHttpContextAccessor _httpContextAccessor;

private const long MaxIconSize = 5 * 1024 * 1024;
    private const string AllCategoriesCacheKey = "admin_categories_all";
    private static readonly TimeSpan CacheDuration =
        TimeSpan.FromMinutes(10);

public AdminCategoryService(
    AppDbContext context,
    IMemoryCache cache,
    IWebHostEnvironment environment,
    IHttpContextAccessor httpContextAccessor)
{
    _context = context;
    _cache = cache;
    _environment = environment;
    _httpContextAccessor = httpContextAccessor;
}

    public async Task<IEnumerable<AdminCategoryResponseDto>> GetAllAsync()
    {
        if (_cache.TryGetValue(
                AllCategoriesCacheKey,
                out IEnumerable<AdminCategoryResponseDto>? cached))
        {
            return cached!;
        }

        var categories = await _context.Categories
            .OrderBy(c => c.Name)
.Select(c => new AdminCategoryResponseDto
{
    Id = c.Id,
    Name = c.Name,
    Slug = c.Slug,
    IconImageUrl = c.IconImageUrl
})
            .ToListAsync();

        _cache.Set(
            AllCategoriesCacheKey,
            categories,
            CacheDuration);

        return categories;
    }

    public async Task<AdminCategoryResponseDto?> GetBySlugAsync(
        string slug)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Slug == slug);

        if (category == null)
            return null;

return new AdminCategoryResponseDto
{
    Id = category.Id,
    Name = category.Name,
    Slug = category.Slug,
    IconImageUrl = category.IconImageUrl
};
    }


public async Task<AdminCategoryResponseDto> CreateAsync(
    AdminCreateCategoryDto dto)
{
    var name = dto.Name.Trim();
    var slug = dto.Slug.Trim();

    if (string.IsNullOrWhiteSpace(name))
        throw new BadRequestException("Category name is required.");

    if (!IsValidSlug(slug))
        throw new BadRequestException(
            "Slug must contain lowercase letters, numbers, and single hyphens only.");

    if (await _context.Categories.AnyAsync(c => c.Name == name))
        throw new BadRequestException("Category already exists.");

    if (await _context.Categories.AnyAsync(c => c.Slug == slug))
        throw new BadRequestException(
            "This slug is already in use. Choose another slug.");

    var iconUrl = dto.IconImageUrl;

    if (dto.IconImage is { Length: > 0 })
        iconUrl = await SaveIconAsync(dto.IconImage);

    var category = new Category
    {
        Name = name,
        Slug = slug,
        IconImageUrl = iconUrl
    };

    _context.Categories.Add(category);

    await _context.SaveChangesAsync();

    _cache.Remove(AllCategoriesCacheKey);

    return new AdminCategoryResponseDto
    {
        Id = category.Id,
        Name = category.Name,
        Slug = category.Slug,
        IconImageUrl = category.IconImageUrl
    };
}


 public async Task<AdminCategoryResponseDto?> UpdateAsync(
    string slug,
    AdminUpdateCategoryDto dto)
{
    var category = await _context.Categories
        .FirstOrDefaultAsync(c => c.Slug == slug);

    if (category == null)
        throw new NotFoundException("Category not found.");

    var name = dto.Name.Trim();
    var newSlug = dto.Slug.Trim();

    if (string.IsNullOrWhiteSpace(name))
        throw new BadRequestException("Category name is required.");

    if (!IsValidSlug(newSlug))
        throw new BadRequestException(
            "Slug must contain lowercase letters, numbers, and single hyphens only.");

    var duplicateName = await _context.Categories
        .AnyAsync(c => c.Id != category.Id && c.Name == name);

    if (duplicateName)
        throw new BadRequestException("Category already exists.");

    var duplicateSlug = await _context.Categories
        .AnyAsync(c => c.Id != category.Id && c.Slug == newSlug);

    if (duplicateSlug)
        throw new BadRequestException(
            "This slug is already in use. Choose another slug.");

    var oldIconUrl = category.IconImageUrl;
    var newIconUrl = oldIconUrl;

    if (dto.IconImage is { Length: > 0 })
    {
        newIconUrl = await SaveIconAsync(dto.IconImage);
    }
    else if (!string.IsNullOrWhiteSpace(dto.IconImageUrl))
    {
        newIconUrl = dto.IconImageUrl.Trim();
    }

    category.Name = name;
    category.Slug = newSlug;
    category.IconImageUrl = newIconUrl;

    await _context.SaveChangesAsync();

    if (oldIconUrl != newIconUrl)
        DeleteOldIcon(oldIconUrl);

    _cache.Remove(AllCategoriesCacheKey);

    return new AdminCategoryResponseDto
    {
        Id = category.Id,
        Name = category.Name,
        Slug = category.Slug,
        IconImageUrl = category.IconImageUrl
    };
}

public async Task DeleteIconAsync(string slug)
{
    var category = await _context.Categories
        .FirstOrDefaultAsync(c => c.Slug == slug);

    if (category == null)
        throw new NotFoundException("Category not found.");

    var oldIconUrl = category.IconImageUrl;

    category.IconImageUrl = null;

    await _context.SaveChangesAsync();

    DeleteOldIcon(oldIconUrl);

    _cache.Remove(AllCategoriesCacheKey);
}
    public async Task DeleteAsync(int id)
{
    var category = await _context.Categories
        .FirstOrDefaultAsync(c => c.Id == id);

    if (category == null)
        throw new NotFoundException("Category not found.");

    var oldIconUrl = category.IconImageUrl;

    _context.Categories.Remove(category);

    await _context.SaveChangesAsync();

    DeleteOldIcon(oldIconUrl);

    _cache.Remove(AllCategoriesCacheKey);
}

    private async Task<string> GenerateUniqueSlugAsync(
        string name,
        int? excludeCategoryId = null)
    {
        var baseSlug = CreateSlug(name);

        if (string.IsNullOrWhiteSpace(baseSlug))
            baseSlug = "category";

        var candidate = baseSlug;
        var suffix = 2;

        while (await _context.Categories.AnyAsync(c =>
                   c.Slug == candidate &&
                   (!excludeCategoryId.HasValue ||
                    c.Id != excludeCategoryId.Value)))
        {
            candidate = $"{baseSlug}-{suffix}";
            suffix++;
        }

        return candidate;
    }

    private static string CreateSlug(string value)
    {
        var normalized = value
            .Trim()
            .Normalize(NormalizationForm.FormKC)
            .ToLowerInvariant();

        var result = new StringBuilder();
        var previousWasSeparator = true;

        foreach (var character in normalized)
        {
            if (char.IsLetterOrDigit(character))
            {
                result.Append(character);
                previousWasSeparator = false;
            }
            else if (!previousWasSeparator)
            {
                result.Append('-');
                previousWasSeparator = true;
            }
        }

        return result.ToString().Trim('-');
    }
    private static async Task<bool> IsValidImageAsync(
    IFormFile file,
    string extension)
{
    var header = new byte[12];

    await using var stream = file.OpenReadStream();

    var bytesRead = await stream.ReadAsync(header.AsMemory(0, header.Length));

    return extension switch
    {
        ".jpg" or ".jpeg" =>
            bytesRead >= 3 &&
            header[0] == 0xFF &&
            header[1] == 0xD8 &&
            header[2] == 0xFF,

        ".png" =>
            bytesRead >= 8 &&
            header[0] == 0x89 &&
            header[1] == 0x50 &&
            header[2] == 0x4E &&
            header[3] == 0x47,

        ".gif" =>
            bytesRead >= 6 &&
            System.Text.Encoding.ASCII.GetString(header, 0, 6)
                is "GIF87a" or "GIF89a",

        ".webp" =>
            bytesRead >= 12 &&
            System.Text.Encoding.ASCII.GetString(header, 0, 4) == "RIFF" &&
            System.Text.Encoding.ASCII.GetString(header, 8, 4) == "WEBP",

        _ => false
    };
}
private void DeleteOldIcon(string? imageUrl)
{
    if (string.IsNullOrWhiteSpace(imageUrl))
        return;

    string path;

    if (Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri))
        path = uri.AbsolutePath;
    else
        path = imageUrl;

    const string prefix = "/uploads/categories/";

    if (!path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        return;

    var fileName = Path.GetFileName(path);

    if (string.IsNullOrWhiteSpace(fileName))
        return;

    var webRoot = _environment.WebRootPath
                  ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

    var filePath = Path.Combine(
        webRoot,
        "uploads",
        "categories",
        fileName);

    if (System.IO.File.Exists(filePath))
        System.IO.File.Delete(filePath);
}
private async Task<string> SaveIconAsync(IFormFile file)
{
    if (file.Length == 0)
        throw new BadRequestException("The uploaded image is empty.");

    if (file.Length > MaxIconSize)
        throw new BadRequestException("Maximum image size is 5 MB.");

    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

    var allowedExtensions = new[]
    {
        ".jpg", ".jpeg", ".png", ".gif", ".webp"
    };

    if (!allowedExtensions.Contains(extension))
        throw new BadRequestException(
            "Only JPG, JPEG, PNG, GIF and WEBP images are allowed.");

    var webRoot = _environment.WebRootPath
                  ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

    var uploadFolder = Path.Combine(
        webRoot,
        "uploads",
        "categories");

    Directory.CreateDirectory(uploadFolder);

    var fileName = $"{Guid.NewGuid():N}.webp";
    var filePath = Path.Combine(uploadFolder, fileName);

    try
    {
        await using var inputStream = file.OpenReadStream();

        using var image = await Image.LoadAsync(inputStream);

        image.Mutate(x => x.Resize(new ResizeOptions
        {
            Size = new Size(512, 512),
            Mode = ResizeMode.Max
        }));

        var encoder = new WebpEncoder
        {
            Quality = 85
        };

        await image.SaveAsync(filePath, encoder);
    }
    catch (UnknownImageFormatException)
    {
        throw new BadRequestException("Invalid image format.");
    }
    catch (InvalidImageContentException)
    {
        throw new BadRequestException("Invalid image content.");
    }
    catch
    {
        if (System.IO.File.Exists(filePath))
            System.IO.File.Delete(filePath);

        throw;
    }

    var request = _httpContextAccessor.HttpContext?.Request;

    if (request == null)
    {
        if (System.IO.File.Exists(filePath))
            System.IO.File.Delete(filePath);

        throw new InvalidOperationException("HTTP request is unavailable.");
    }

    return $"{request.Scheme}://{request.Host}/uploads/categories/{fileName}";
}
    private static bool IsValidSlug(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug) || slug.Length > 150)
            return false;

        if (slug[0] == '-' || slug[^1] == '-')
            return false;

        var previousWasHyphen = false;

        foreach (var character in slug)
        {
            if (character == '-')
            {
                if (previousWasHyphen)
                    return false;

                previousWasHyphen = true;
            }
            else if (character >= 'a' && character <= 'z' ||
                     character >= '0' && character <= '9')
            {
                previousWasHyphen = false;
            }
            else
            {
                return false;
            }
        }

        return true;
    }

}