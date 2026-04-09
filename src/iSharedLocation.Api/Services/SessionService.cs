using System.Collections.Concurrent;
using iSharedLocation.Shared.Models;

namespace iSharedLocation.Api.Services;

public class SessionService
{
    private readonly ConcurrentDictionary<string, LocationSession> _sessions = new();

    public LocationSession CreateSession(string name, string creatorName, int? expiresInMinutes)
    {
        var session = new LocationSession
        {
            Name = name,
            CreatorName = creatorName,
            ExpiresAt = expiresInMinutes.HasValue
                ? DateTime.UtcNow.AddMinutes(expiresInMinutes.Value)
                : null
        };
        _sessions[session.Id] = session;
        return session;
    }

    public LocationSession? GetSession(string id) =>
        _sessions.TryGetValue(id, out var session) ? session : null;

    public LocationSession? GetSessionByToken(string token) =>
        _sessions.Values.FirstOrDefault(s => s.Token == token);

    public bool ValidateToken(string id, string token)
    {
        var session = GetSession(id);
        return session is not null && session.Token == token && session.IsActive && !IsExpired(session);
    }

    public LocationEntry? AddLocation(string sessionId, string userName, double latitude, double longitude, double? accuracy)
    {
        var session = GetSession(sessionId);
        if (session is null || !session.IsActive || IsExpired(session))
            return null;

        var entry = new LocationEntry
        {
            UserName = userName,
            Latitude = latitude,
            Longitude = longitude,
            Accuracy = accuracy
        };

        session.Locations.Add(entry);
        return entry;
    }

    public List<LocationEntry> GetLocations(string sessionId) =>
        GetSession(sessionId)?.Locations ?? [];

    public LocationEntry? GetLatestLocation(string sessionId, string? userName = null)
    {
        var locations = GetLocations(sessionId);
        return userName is not null
            ? locations.Where(l => l.UserName == userName).MaxBy(l => l.Timestamp)
            : locations.MaxBy(l => l.Timestamp);
    }

    public bool EndSession(string id)
    {
        var session = GetSession(id);
        if (session is null) return false;
        session.IsActive = false;
        return true;
    }

    public List<LocationSession> GetActiveSessions() =>
        _sessions.Values.Where(s => s.IsActive && !IsExpired(s)).ToList();

    public void CleanupExpiredSessions()
    {
        var expired = _sessions.Where(kvp => IsExpired(kvp.Value)).Select(kvp => kvp.Key).ToList();
        foreach (var key in expired)
        {
            if (_sessions.TryGetValue(key, out var session))
                session.IsActive = false;
        }
    }

    private static bool IsExpired(LocationSession session) =>
        session.ExpiresAt.HasValue && session.ExpiresAt.Value < DateTime.UtcNow;
}
