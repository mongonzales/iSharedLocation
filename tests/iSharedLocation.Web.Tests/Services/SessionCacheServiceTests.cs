using iSharedLocation.Web.Services;
using Microsoft.JSInterop;

namespace iSharedLocation.Web.Tests.Services;

public class SessionCacheServiceTests
{
    #region MockJSRuntime

    private class MockJSRuntime : IJSRuntime
    {
        private readonly Dictionary<string, string?> _storage = new();

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args)
        {
            return InvokeAsync<TValue>(identifier, CancellationToken.None, args);
        }

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args)
        {
            if (identifier == "localStorage.getItem" && args?.Length > 0)
            {
                var key = args[0]?.ToString() ?? "";
                _storage.TryGetValue(key, out var value);
                return ValueTask.FromResult((TValue)(object)value!);
            }

            if (identifier == "localStorage.setItem" && args?.Length >= 2)
            {
                var key = args[0]?.ToString() ?? "";
                var value = args[1]?.ToString();
                _storage[key] = value;
                return ValueTask.FromResult(default(TValue)!);
            }

            return ValueTask.FromResult(default(TValue)!);
        }
    }

    #endregion

    [Fact]
    public async Task GetCachedSessionsAsync_ShouldReturnEmptyList_WhenNoCachedSessions()
    {
        var jsRuntime = new MockJSRuntime();
        var service = new SessionCacheService(jsRuntime);

        var result = await service.GetCachedSessionsAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task SaveSessionAsync_ShouldPersistSession()
    {
        var jsRuntime = new MockJSRuntime();
        var service = new SessionCacheService(jsRuntime);

        await service.SaveSessionAsync("session1", "token1", "Test Session");
        var result = await service.GetCachedSessionsAsync();

        Assert.Single(result);
        Assert.Equal("session1", result[0].SessionId);
        Assert.Equal("token1", result[0].Token);
        Assert.Equal("Test Session", result[0].Name);
    }

    [Fact]
    public async Task SaveSessionAsync_ShouldNotDuplicateSameSession()
    {
        var jsRuntime = new MockJSRuntime();
        var service = new SessionCacheService(jsRuntime);

        await service.SaveSessionAsync("session1", "token1", "Test Session");
        await service.SaveSessionAsync("session1", "token1", "Updated Name");

        var result = await service.GetCachedSessionsAsync();
        Assert.Single(result);
        Assert.Equal("Updated Name", result[0].Name);
    }

    [Fact]
    public async Task SaveSessionAsync_ShouldInsertAtFront()
    {
        var jsRuntime = new MockJSRuntime();
        var service = new SessionCacheService(jsRuntime);

        await service.SaveSessionAsync("session1", "token1", "First");
        await service.SaveSessionAsync("session2", "token2", "Second");

        var result = await service.GetCachedSessionsAsync();
        Assert.Equal(2, result.Count);
        Assert.Equal("session2", result[0].SessionId);
    }

    [Fact]
    public async Task SaveSessionAsync_ShouldLimitTo20Sessions()
    {
        var jsRuntime = new MockJSRuntime();
        var service = new SessionCacheService(jsRuntime);

        for (int i = 0; i < 25; i++)
        {
            await service.SaveSessionAsync($"session{i}", $"token{i}", $"Session {i}");
        }

        var result = await service.GetCachedSessionsAsync();
        Assert.Equal(20, result.Count);
    }

    [Fact]
    public async Task RemoveSessionAsync_ShouldRemoveSpecificSession()
    {
        var jsRuntime = new MockJSRuntime();
        var service = new SessionCacheService(jsRuntime);

        await service.SaveSessionAsync("session1", "token1", "First");
        await service.SaveSessionAsync("session2", "token2", "Second");

        await service.RemoveSessionAsync("session1");

        var result = await service.GetCachedSessionsAsync();
        Assert.Single(result);
        Assert.Equal("session2", result[0].SessionId);
    }

    [Fact]
    public async Task RemoveSessionAsync_ShouldHandleNonExistentSession()
    {
        var jsRuntime = new MockJSRuntime();
        var service = new SessionCacheService(jsRuntime);

        await service.SaveSessionAsync("session1", "token1", "First");

        await service.RemoveSessionAsync("nonexistent");

        var result = await service.GetCachedSessionsAsync();
        Assert.Single(result);
    }
}
