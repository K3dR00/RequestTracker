using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using RequestTracker.Models;

namespace RequestTracker.UI.Services;

public class ApiClient
{
    private readonly HttpClient _http;

    private static readonly JsonSerializerOptions _json = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public ApiClient(HttpClient http) => _http = http;

    public async Task<List<UserRequest>> GetRequestsAsync()
        => await _http.GetFromJsonAsync<List<UserRequest>>("api/requests", _json)
           ?? new List<UserRequest>();

    public async Task<UserRequest> CreateAsync(RequestCreateDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/requests", dto, _json);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<UserRequest>(_json))!;
    }

    public async Task UpdateAsync(Guid id, RequestUpdateDto dto)
    {
        var response = await _http.PutAsJsonAsync($"api/requests/{id}", dto, _json);
        response.EnsureSuccessStatusCode();
    }

    public async Task ChangeStatusAsync(Guid id, RequestStatus status)
    {
        var response = await _http.PutAsJsonAsync(
            $"api/requests/{id}/status",
            new ChangeStatusDto { Status = status }, _json);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"api/requests/{id}");
        response.EnsureSuccessStatusCode();
    }
}
