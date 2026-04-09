using iSharedLocation.Shared.DTOs;
using iSharedLocation.Shared.Models;

namespace iSharedLocation.Api.Tests.Models;

public class LocationSessionTests
{
    [Fact]
    public void LocationSession_ShouldHaveDefaults()
    {
        var session = new LocationSession();

        Assert.NotEmpty(session.Id);
        Assert.Equal(12, session.Id.Length);
        Assert.NotEmpty(session.Token);
        Assert.True(session.IsActive);
        Assert.Empty(session.Locations);
        Assert.Equal(string.Empty, session.Name);
        Assert.Equal(string.Empty, session.CreatorName);
    }

    [Fact]
    public void LocationSession_ShouldGenerateUniqueIds()
    {
        var session1 = new LocationSession();
        var session2 = new LocationSession();

        Assert.NotEqual(session1.Id, session2.Id);
    }

    [Fact]
    public void LocationSession_ShouldGenerateUniqueTokens()
    {
        var session1 = new LocationSession();
        var session2 = new LocationSession();

        Assert.NotEqual(session1.Token, session2.Token);
    }
}

public class LocationEntryTests
{
    [Fact]
    public void LocationEntry_ShouldHaveDefaults()
    {
        var entry = new LocationEntry();

        Assert.NotEmpty(entry.Id);
        Assert.Equal(8, entry.Id.Length);
        Assert.Equal(string.Empty, entry.UserName);
        Assert.Equal(0, entry.Latitude);
        Assert.Equal(0, entry.Longitude);
        Assert.Null(entry.Accuracy);
    }

    [Fact]
    public void LocationEntry_ShouldSetTimestampToUtcNow()
    {
        var before = DateTime.UtcNow;
        var entry = new LocationEntry();
        var after = DateTime.UtcNow;

        Assert.True(entry.Timestamp >= before);
        Assert.True(entry.Timestamp <= after);
    }
}

public class DtoTests
{
    [Fact]
    public void CreateSessionRequest_ShouldHaveDefaultExpiresInMinutes()
    {
        var request = new CreateSessionRequest("Test", "User");

        Assert.Equal(60, request.ExpiresInMinutes);
    }

    [Fact]
    public void CreateSessionRequest_ShouldAllowCustomExpiry()
    {
        var request = new CreateSessionRequest("Test", "User", 30);

        Assert.Equal(30, request.ExpiresInMinutes);
    }

    [Fact]
    public void UpdateLocationRequest_ShouldStoreValues()
    {
        var request = new UpdateLocationRequest("Alice", 14.5995, 120.9842, 10.5);

        Assert.Equal("Alice", request.UserName);
        Assert.Equal(14.5995, request.Latitude);
        Assert.Equal(120.9842, request.Longitude);
        Assert.Equal(10.5, request.Accuracy);
    }

    [Fact]
    public void ApiResponse_ShouldHaveDefaultNullError()
    {
        var response = new ApiResponse(true);

        Assert.True(response.Success);
        Assert.Null(response.Error);
    }

    [Fact]
    public void ApiResponseGeneric_ShouldWrapData()
    {
        var response = new ApiResponse<string>(true, "test data");

        Assert.True(response.Success);
        Assert.Equal("test data", response.Data);
        Assert.Null(response.Error);
    }
}
