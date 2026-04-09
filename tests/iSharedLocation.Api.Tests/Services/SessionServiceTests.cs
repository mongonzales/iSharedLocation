using iSharedLocation.Api.Services;
using iSharedLocation.Shared.Models;

namespace iSharedLocation.Api.Tests.Services;

public class SessionServiceTests
{
    private readonly SessionService _service = new();

    #region CreateSession

    [Fact]
    public void CreateSession_ShouldReturnSession_WhenValidInput()
    {
        var result = _service.CreateSession("Test Session", "Mon", 60);

        Assert.NotNull(result);
        Assert.Equal("Test Session", result.Name);
        Assert.Equal("Mon", result.CreatorName);
        Assert.True(result.IsActive);
        Assert.NotEmpty(result.Id);
        Assert.NotEmpty(result.Token);
    }

    [Fact]
    public void CreateSession_ShouldSetExpiry_WhenExpiresInMinutesProvided()
    {
        var before = DateTime.UtcNow;
        var result = _service.CreateSession("Test", "User", 30);
        var after = DateTime.UtcNow;

        Assert.NotNull(result.ExpiresAt);
        Assert.True(result.ExpiresAt >= before.AddMinutes(30));
        Assert.True(result.ExpiresAt <= after.AddMinutes(30));
    }

    [Fact]
    public void CreateSession_ShouldNotSetExpiry_WhenExpiresInMinutesIsNull()
    {
        var result = _service.CreateSession("Test", "User", null);

        Assert.Null(result.ExpiresAt);
    }

    [Theory]
    [InlineData("Session A", "Alice")]
    [InlineData("Session B", "Bob")]
    [InlineData("Meeting Point", "Charlie")]
    public void CreateSession_ShouldCreateUniqueSessions_ForDifferentInputs(string name, string creator)
    {
        var result = _service.CreateSession(name, creator, 60);

        Assert.Equal(name, result.Name);
        Assert.Equal(creator, result.CreatorName);
    }

    #endregion

    #region GetSession

    [Fact]
    public void GetSession_ShouldReturnSession_WhenSessionExists()
    {
        var created = _service.CreateSession("Test", "User", 60);

        var result = _service.GetSession(created.Id);

        Assert.NotNull(result);
        Assert.Equal(created.Id, result.Id);
    }

    [Fact]
    public void GetSession_ShouldReturnNull_WhenSessionDoesNotExist()
    {
        var result = _service.GetSession("nonexistent");

        Assert.Null(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc123")]
    [InlineData("zzzzzzzzzzzz")]
    public void GetSession_ShouldReturnNull_ForInvalidIds(string id)
    {
        var result = _service.GetSession(id);

        Assert.Null(result);
    }

    #endregion

    #region GetSessionByToken

    [Fact]
    public void GetSessionByToken_ShouldReturnSession_WhenTokenValid()
    {
        var created = _service.CreateSession("Test", "User", 60);

        var result = _service.GetSessionByToken(created.Token);

        Assert.NotNull(result);
        Assert.Equal(created.Id, result.Id);
    }

    [Fact]
    public void GetSessionByToken_ShouldReturnNull_WhenTokenInvalid()
    {
        _service.CreateSession("Test", "User", 60);

        var result = _service.GetSessionByToken("invalid-token");

        Assert.Null(result);
    }

    #endregion

    #region ValidateToken

    [Fact]
    public void ValidateToken_ShouldReturnTrue_WhenTokenMatchesActiveSession()
    {
        var created = _service.CreateSession("Test", "User", 60);

        var result = _service.ValidateToken(created.Id, created.Token);

        Assert.True(result);
    }

    [Fact]
    public void ValidateToken_ShouldReturnFalse_WhenTokenDoesNotMatch()
    {
        var created = _service.CreateSession("Test", "User", 60);

        var result = _service.ValidateToken(created.Id, "wrong-token");

        Assert.False(result);
    }

    [Fact]
    public void ValidateToken_ShouldReturnFalse_WhenSessionEnded()
    {
        var created = _service.CreateSession("Test", "User", 60);
        _service.EndSession(created.Id);

        var result = _service.ValidateToken(created.Id, created.Token);

        Assert.False(result);
    }

    [Fact]
    public void ValidateToken_ShouldReturnFalse_WhenSessionDoesNotExist()
    {
        var result = _service.ValidateToken("nonexistent", "token");

        Assert.False(result);
    }

    #endregion

    #region AddLocation

    [Fact]
    public void AddLocation_ShouldReturnEntry_WhenSessionActive()
    {
        var session = _service.CreateSession("Test", "User", 60);

        var result = _service.AddLocation(session.Id, "Alice", 14.5995, 120.9842, 10.0);

        Assert.NotNull(result);
        Assert.Equal("Alice", result.UserName);
        Assert.Equal(14.5995, result.Latitude);
        Assert.Equal(120.9842, result.Longitude);
        Assert.Equal(10.0, result.Accuracy);
    }

    [Fact]
    public void AddLocation_ShouldReturnNull_WhenSessionDoesNotExist()
    {
        var result = _service.AddLocation("nonexistent", "Alice", 14.5, 120.9, null);

        Assert.Null(result);
    }

    [Fact]
    public void AddLocation_ShouldReturnNull_WhenSessionEnded()
    {
        var session = _service.CreateSession("Test", "User", 60);
        _service.EndSession(session.Id);

        var result = _service.AddLocation(session.Id, "Alice", 14.5, 120.9, null);

        Assert.Null(result);
    }

    [Fact]
    public void AddLocation_ShouldAcceptNullAccuracy()
    {
        var session = _service.CreateSession("Test", "User", 60);

        var result = _service.AddLocation(session.Id, "Alice", 14.5, 120.9, null);

        Assert.NotNull(result);
        Assert.Null(result.Accuracy);
    }

    [Fact]
    public void AddLocation_ShouldAllowMultipleLocationsFromSameUser()
    {
        var session = _service.CreateSession("Test", "User", 60);

        _service.AddLocation(session.Id, "Alice", 14.5, 120.9, null);
        _service.AddLocation(session.Id, "Alice", 14.6, 121.0, null);

        var locations = _service.GetLocations(session.Id);
        Assert.Equal(2, locations.Count);
    }

    #endregion

    #region GetLocations

    [Fact]
    public void GetLocations_ShouldReturnAllLocations_WhenSessionHasLocations()
    {
        var session = _service.CreateSession("Test", "User", 60);
        _service.AddLocation(session.Id, "Alice", 14.5, 120.9, null);
        _service.AddLocation(session.Id, "Bob", 14.6, 121.0, null);

        var result = _service.GetLocations(session.Id);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void GetLocations_ShouldReturnEmptyList_WhenNoLocations()
    {
        var session = _service.CreateSession("Test", "User", 60);

        var result = _service.GetLocations(session.Id);

        Assert.Empty(result);
    }

    [Fact]
    public void GetLocations_ShouldReturnEmptyList_WhenSessionDoesNotExist()
    {
        var result = _service.GetLocations("nonexistent");

        Assert.Empty(result);
    }

    #endregion

    #region GetLatestLocation

    [Fact]
    public void GetLatestLocation_ShouldReturnMostRecent_WhenMultipleLocationsExist()
    {
        var session = _service.CreateSession("Test", "User", 60);
        _service.AddLocation(session.Id, "Alice", 14.5, 120.9, null);
        Thread.Sleep(10); // Ensure different timestamps
        var latest = _service.AddLocation(session.Id, "Alice", 14.6, 121.0, null);

        var result = _service.GetLatestLocation(session.Id);

        Assert.NotNull(result);
        Assert.Equal(latest!.Latitude, result.Latitude);
    }

    [Fact]
    public void GetLatestLocation_ShouldFilterByUserName_WhenProvided()
    {
        var session = _service.CreateSession("Test", "User", 60);
        _service.AddLocation(session.Id, "Alice", 14.5, 120.9, null);
        Thread.Sleep(10);
        _service.AddLocation(session.Id, "Bob", 14.6, 121.0, null);

        var result = _service.GetLatestLocation(session.Id, "Alice");

        Assert.NotNull(result);
        Assert.Equal("Alice", result.UserName);
    }

    [Fact]
    public void GetLatestLocation_ShouldReturnNull_WhenNoLocations()
    {
        var session = _service.CreateSession("Test", "User", 60);

        var result = _service.GetLatestLocation(session.Id);

        Assert.Null(result);
    }

    #endregion

    #region EndSession

    [Fact]
    public void EndSession_ShouldReturnTrue_WhenSessionExists()
    {
        var session = _service.CreateSession("Test", "User", 60);

        var result = _service.EndSession(session.Id);

        Assert.True(result);
    }

    [Fact]
    public void EndSession_ShouldDeactivateSession()
    {
        var session = _service.CreateSession("Test", "User", 60);

        _service.EndSession(session.Id);

        var retrieved = _service.GetSession(session.Id);
        Assert.NotNull(retrieved);
        Assert.False(retrieved.IsActive);
    }

    [Fact]
    public void EndSession_ShouldReturnFalse_WhenSessionDoesNotExist()
    {
        var result = _service.EndSession("nonexistent");

        Assert.False(result);
    }

    #endregion

    #region GetActiveSessions

    [Fact]
    public void GetActiveSessions_ShouldReturnOnlyActiveSessions()
    {
        var session1 = _service.CreateSession("Active", "User", 60);
        var session2 = _service.CreateSession("Ended", "User", 60);
        _service.EndSession(session2.Id);

        var result = _service.GetActiveSessions();

        Assert.Single(result);
        Assert.Equal(session1.Id, result[0].Id);
    }

    [Fact]
    public void GetActiveSessions_ShouldReturnEmptyList_WhenNoActiveSessions()
    {
        // Fresh service with no sessions
        var service = new SessionService();

        var result = service.GetActiveSessions();

        Assert.Empty(result);
    }

    #endregion

    #region CleanupExpiredSessions

    [Fact]
    public void CleanupExpiredSessions_ShouldDeactivateExpiredSessions()
    {
        // Create a session that expires immediately
        var session = _service.CreateSession("Expiring", "User", 0);

        // Wait a tiny bit to ensure expiry
        Thread.Sleep(10);
        _service.CleanupExpiredSessions();

        var retrieved = _service.GetSession(session.Id);
        Assert.NotNull(retrieved);
        Assert.False(retrieved.IsActive);
    }

    #endregion
}
