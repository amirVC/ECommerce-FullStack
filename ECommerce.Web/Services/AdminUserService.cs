using System.Text;
using System.Text.Json;
using ECommerce.Web.DTOs;
using ECommerce.Web.Interfaces;
using ECommerce.Web.Services.Base;

namespace ECommerce.Web.Services;

public class AdminUserService : ApiServiceBase, IAdminUserService
{
    public AdminUserService(
        IHttpClientFactory httpClientFactory,
        IHttpContextAccessor httpContextAccessor)
        : base(httpClientFactory, httpContextAccessor)
    {
    }

    public async Task<List<AdminUserDto>> GetAllAsync()
    {
        var client = CreateClient();

        var response = await client.GetAsync("api/admin/users");

        response.EnsureSuccessStatusCode();

        return await DeserializeAsync<List<AdminUserDto>>(response)
               ?? new();
    }

    public async Task<AdminUserDetailsDto?> GetByPublicIdAsync(Guid publicId)
    {
        var client = CreateClient();

        var response = await client.GetAsync(
            $"api/admin/users/{publicId}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        return await DeserializeAsync<AdminUserDetailsDto>(response);
    }

    public async Task UpdateRoleAsync(
        Guid publicId,
        UpdateUserRoleDto dto)
    {
        var client = CreateClient();

        var response = await client.PutAsync(
            $"api/admin/users/{publicId}/role",
            new StringContent(
                JsonSerializer.Serialize(dto),
                Encoding.UTF8,
                "application/json"));

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid publicId)
    {
        var client = CreateClient();

        var response = await client.DeleteAsync(
            $"api/admin/users/{publicId}");

        if (!response.IsSuccessStatusCode)
        {
            var error = await ReadErrorAsync(response);
            throw new Exception(error);
        }
    }
}