using System.Text;
using System.Text.Json;
using ECommerce.Web.DTOs;
using ECommerce.Web.Interfaces;
using ECommerce.Web.Services.Base;

namespace ECommerce.Web.Services;

public class AdminCategoryService : ApiServiceBase, IAdminCategoryService
{
    public AdminCategoryService(
        IHttpClientFactory httpClientFactory,
        IHttpContextAccessor httpContextAccessor)
        : base(httpClientFactory, httpContextAccessor)
    {
    }

    // GET ALL CATEGORIES
    public async Task<List<AdminCategoryDto>> GetAllAsync()
    {
        var client = CreateClient();

        var response = await client.GetAsync(
            "api/admin/categories");

        response.EnsureSuccessStatusCode();

        return await DeserializeAsync<List<AdminCategoryDto>>(response)
               ?? new List<AdminCategoryDto>();
    }

    // CREATE CATEGORY
    public async Task<AdminCategoryDto> CreateAsync(
        AdminCreateCategoryDto dto)
    {
        var client = CreateClient();

        using var content = CreateCategoryContent(
            dto.Name,
            dto.Slug,
            dto.IconImageUrl,
            dto.IconImage);

        var response = await client.PostAsync(
            "api/admin/categories",
            content);

        response.EnsureSuccessStatusCode();

        return (await DeserializeAsync<AdminCategoryDto>(response))!;
    }

    // GET CATEGORY BY SLUG
    public async Task<AdminCategoryDto?> GetBySlugAsync(string slug)
    {
        var client = CreateClient();

        var response = await client.GetAsync(
            $"api/admin/categories/{Uri.EscapeDataString(slug)}");

        if (!response.IsSuccessStatusCode)
            return null;

        return await DeserializeAsync<AdminCategoryDto>(response);
    }

    // UPDATE CATEGORY
    public async Task<AdminCategoryDto> UpdateAsync(
        string slug,
        AdminUpdateCategoryDto dto)
    {
        var client = CreateClient();

        using var content = CreateCategoryContent(
            dto.Name,
            dto.Slug,
            dto.IconImageUrl,
            dto.IconImage);

        var response = await client.PutAsync(
            $"api/admin/categories/{Uri.EscapeDataString(slug)}",
            content);

        response.EnsureSuccessStatusCode();

        return (await DeserializeAsync<AdminCategoryDto>(response))!;
    }

    // DELETE CATEGORY ICON
    public async Task DeleteIconAsync(string slug)
    {
        var client = CreateClient();

        var response = await client.DeleteAsync(
            $"api/admin/categories/{Uri.EscapeDataString(slug)}/icon");

        response.EnsureSuccessStatusCode();
    }

    // DELETE CATEGORY
    public async Task DeleteAsync(int id)
    {
        var client = CreateClient();

        var response = await client.DeleteAsync(
            $"api/admin/categories/{id}");

        response.EnsureSuccessStatusCode();
    }

    // CREATE MULTIPART CONTENT
    private static MultipartFormDataContent CreateCategoryContent(
        string name,
        string slug,
        string? iconImageUrl,
        IFormFile? iconImage)
    {
        var content = new MultipartFormDataContent();

        content.Add(
            new StringContent(name),
            "Name");

        content.Add(
            new StringContent(slug),
            "Slug");

        if (!string.IsNullOrWhiteSpace(iconImageUrl))
        {
            content.Add(
                new StringContent(iconImageUrl),
                "IconImageUrl");
        }

        if (iconImage is { Length: > 0 })
        {
            var fileContent = new StreamContent(
                iconImage.OpenReadStream());

            fileContent.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue(
                    iconImage.ContentType);

            content.Add(
                fileContent,
                "IconImage",
                Path.GetFileName(iconImage.FileName));
        }

        return content;
    }
}