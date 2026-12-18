using System.Net.Http.Json;
using Shop.WinForms.Models;

namespace Shop.WinForms.Services;

public sealed class GoodsApiClient(HttpClient httpClient)
{
    public async Task<List<GoodResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<GoodResponseDto>>(
            "api/Goods",
            cancellationToken
        ) ?? [];
    }

    public async Task<GoodResponseDto?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<GoodResponseDto>(
            $"api/Goods/{id}",
            cancellationToken
        );
    }

    public async Task<GoodResponseDto> CreateAsync(
        GoodUpsertDto good,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync(
            "api/Goods",
            good,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<GoodResponseDto>(
            cancellationToken: cancellationToken
        ))!;
    }

    public async Task UpdateAsync(
        long id,
        GoodUpsertDto good,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PutAsJsonAsync(
            $"api/Goods/{id}",
            good,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.DeleteAsync(
            $"api/Goods/{id}",
            cancellationToken
        );

        response.EnsureSuccessStatusCode();
    }
}

