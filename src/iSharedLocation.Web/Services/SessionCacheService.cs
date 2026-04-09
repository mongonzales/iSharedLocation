using Microsoft.JSInterop;

namespace iSharedLocation.Web.Services;

public class SessionCacheService(IJSRuntime jsRuntime)
{
    private const string CacheKey = "isharedlocation_sessions";

    public async Task<List<CachedSession>> GetCachedSessionsAsync()
    {
        try
        {
            var json = await jsRuntime.InvokeAsync<string?>("localStorage.getItem", CacheKey);
            if (string.IsNullOrEmpty(json)) return [];
            return System.Text.Json.JsonSerializer.Deserialize<List<CachedSession>>(json) ?? [];
        }
        catch { return []; }
    }

    public async Task SaveSessionAsync(string sessionId, string token, string name)
    {
        var sessions = await GetCachedSessionsAsync();
        sessions.RemoveAll(s => s.SessionId == sessionId);
        sessions.Insert(0, new CachedSession(sessionId, token, name, DateTime.UtcNow));
        if (sessions.Count > 20) sessions = sessions.Take(20).ToList();
        var json = System.Text.Json.JsonSerializer.Serialize(sessions);
        await jsRuntime.InvokeVoidAsync("localStorage.setItem", CacheKey, json);
    }

    public async Task RemoveSessionAsync(string sessionId)
    {
        var sessions = await GetCachedSessionsAsync();
        sessions.RemoveAll(s => s.SessionId == sessionId);
        var json = System.Text.Json.JsonSerializer.Serialize(sessions);
        await jsRuntime.InvokeVoidAsync("localStorage.setItem", CacheKey, json);
    }
}

public record CachedSession(string SessionId, string Token, string Name, DateTime JoinedAt);
