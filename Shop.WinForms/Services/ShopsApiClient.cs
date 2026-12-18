using System.Net.Http.Json;
using Shop.WinForms.Models;

namespace Shop.WinForms.Services;

public sealed class ShopsApiClient(HttpClient httpClient)
{
    public async Task<List<ShopResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<ShopResponseDto>>(
            "api/Shops",
            cancellationToken
        ) ?? [];
    }

    public async Task<ShopResponseDto?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<ShopResponseDto>(
            $"api/Shops/{id}",
            cancellationToken
        );
    }

    public async Task<ShopResponseDto> CreateAsync(
        ShopUpsertDto shop,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync(
            "api/Shops",
            shop,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<ShopResponseDto>(
            cancellationToken: cancellationToken
        ))!;
    }

    public async Task UpdateAsync(
        long id,
        ShopUpsertDto shop,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PutAsJsonAsync(
            $"api/Shops/{id}",
            shop,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.DeleteAsync(
            $"api/Shops/{id}",
            cancellationToken
        );

        response.EnsureSuccessStatusCode();
    }
}

