using System.Net.Http.Json;
using iSharedLocation.Shared.DTOs;

namespace iSharedLocation.Web.Services;

public class LocationApiClient(HttpClient httpClient)
{
    public async Task<ApiResponse<SessionResponse>?> CreateSessionAsync(CreateSessionRequest request) =>
        await PostAsync<ApiResponse<SessionResponse>>("api/sessions", request);

    public async Task<ApiResponse<SessionResponse>?> GetSessionAsync(string id) =>
        await GetAsync<ApiResponse<SessionResponse>>($"api/sessions/{id}");

    public async Task<ApiResponse<LocationEntryResponse>?> UpdateLocationAsync(string sessionId, UpdateLocationRequest request) =>
        await PutAsync<ApiResponse<LocationEntryResponse>>($"api/sessions/{sessionId}/location", request);

    public async Task<ApiResponse<List<LocationEntryResponse>>?> GetLocationsAsync(string sessionId) =>
        await GetAsync<ApiResponse<List<LocationEntryResponse>>>($"api/sessions/{sessionId}/locations");

    public async Task<ApiResponse<SessionResponse>?> JoinByTokenAsync(string token) =>
        await GetAsync<ApiResponse<SessionResponse>>($"api/sessions/join/{token}");

    public async Task<ApiResponse?> EndSessionAsync(string sessionId) =>
        await DeleteAsync<ApiResponse>($"api/sessions/{sessionId}");

    private async Task<T?> GetAsync<T>(string url)
    {
        var response = await httpClient.GetAsync(url);
        return await response.Content.ReadFromJsonAsync<T>();
    }

    private async Task<T?> PostAsync<T>(string url, object data)
    {
        var response = await httpClient.PostAsJsonAsync(url, data);
        return await response.Content.ReadFromJsonAsync<T>();
    }

    private async Task<T?> PutAsync<T>(string url, object data)
    {
        var response = await httpClient.PutAsJsonAsync(url, data);
        return await response.Content.ReadFromJsonAsync<T>();
    }

    private async Task<T?> DeleteAsync<T>(string url)
    {
        var response = await httpClient.DeleteAsync(url);
        return await response.Content.ReadFromJsonAsync<T>();
    }
}
