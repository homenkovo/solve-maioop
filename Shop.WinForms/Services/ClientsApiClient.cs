using System.Net.Http.Json;
using Shop.WinForms.Models;

namespace Shop.WinForms.Services;

public sealed class ClientsApiClient(HttpClient httpClient)
{
    public async Task<List<ClientResponseDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<ClientResponseDto>>(
            "api/Clients",
            cancellationToken
        ) ?? [];
    }

    public async Task<ClientResponseDto?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<ClientResponseDto>(
            $"api/Clients/{id}",
            cancellationToken
        );
    }

    public async Task<ClientResponseDto> CreateAsync(
        ClientUpsertDto client,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync(
            "api/Clients",
            client,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<ClientResponseDto>(
            cancellationToken: cancellationToken
        ))!;
    }

    public async Task UpdateAsync(
        long id,
        ClientUpsertDto client,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PutAsJsonAsync(
            $"api/Clients/{id}",
            client,
            cancellationToken
        );

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        var response = await httpClient.DeleteAsync(
            $"api/Clients/{id}",
            cancellationToken
        );

        response.EnsureSuccessStatusCode();
    }
}

