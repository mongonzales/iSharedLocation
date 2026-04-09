using System.Net;
using System.Net.Http.Json;
using iSharedLocation.Shared.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;

namespace iSharedLocation.Api.Tests.Endpoints;

public class SessionEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public SessionEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    #region POST /api/sessions

    [Fact]
    public async Task CreateSession_ShouldReturnCreated_WhenValidRequest()
    {
        var request = new CreateSessionRequest("Test Session", "Mon", 60);

        var response = await _client.PostAsJsonAsync("/api/sessions", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<SessionResponse>>();
        Assert.NotNull(body);
        Assert.True(body.Success);
        Assert.NotNull(body.Data);
        Assert.Equal("Test Session", body.Data.Name);
        Assert.Equal("Mon", body.Data.CreatorName);
    }

    [Fact]
    public async Task CreateSession_ShouldReturnBadRequest_WhenNameEmpty()
    {
        var request = new CreateSessionRequest("", "Mon", 60);

        var response = await _client.PostAsJsonAsync("/api/sessions", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateSession_ShouldReturnBadRequest_WhenCreatorNameEmpty()
    {
        var request = new CreateSessionRequest("Test", "", 60);

        var response = await _client.PostAsJsonAsync("/api/sessions", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    #endregion

    #region GET /api/sessions/{id}

    [Fact]
    public async Task GetSession_ShouldReturnSession_WhenExists()
    {
        var createRequest = new CreateSessionRequest("Test", "Mon", 60);
        var createResponse = await _client.PostAsJsonAsync("/api/sessions", createRequest);
        var created = await createResponse.Content.ReadFromJsonAsync<ApiResponse<SessionResponse>>();

        var response = await _client.GetAsync($"/api/sessions/{created!.Data!.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<SessionResponse>>();
        Assert.True(body!.Success);
        Assert.Equal(created.Data.Id, body.Data!.Id);
    }

    [Fact]
    public async Task GetSession_ShouldReturnNotFound_WhenDoesNotExist()
    {
        var response = await _client.GetAsync("/api/sessions/nonexistent");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    #endregion

    #region PUT /api/sessions/{id}/location

    [Fact]
    public async Task UpdateLocation_ShouldReturnOk_WhenValidRequest()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/sessions",
            new CreateSessionRequest("Test", "Mon", 60));
        var created = await createResponse.Content.ReadFromJsonAsync<ApiResponse<SessionResponse>>();

        var locationRequest = new UpdateLocationRequest("Alice", 14.5995, 120.9842, 10.0);
        var response = await _client.PutAsJsonAsync($"/api/sessions/{created!.Data!.Id}/location", locationRequest);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<LocationEntryResponse>>();
        Assert.True(body!.Success);
        Assert.Equal("Alice", body.Data!.UserName);
        Assert.Equal(14.5995, body.Data.Latitude);
    }

    [Fact]
    public async Task UpdateLocation_ShouldReturnBadRequest_WhenUserNameEmpty()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/sessions",
            new CreateSessionRequest("Test", "Mon", 60));
        var created = await createResponse.Content.ReadFromJsonAsync<ApiResponse<SessionResponse>>();

        var locationRequest = new UpdateLocationRequest("", 14.5, 120.9, null);
        var response = await _client.PutAsJsonAsync($"/api/sessions/{created!.Data!.Id}/location", locationRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(-91, 0)]
    [InlineData(91, 0)]
    [InlineData(0, -181)]
    [InlineData(0, 181)]
    public async Task UpdateLocation_ShouldReturnBadRequest_WhenCoordinatesOutOfRange(double lat, double lng)
    {
        var createResponse = await _client.PostAsJsonAsync("/api/sessions",
            new CreateSessionRequest("Test", "Mon", 60));
        var created = await createResponse.Content.ReadFromJsonAsync<ApiResponse<SessionResponse>>();

        var locationRequest = new UpdateLocationRequest("Alice", lat, lng, null);
        var response = await _client.PutAsJsonAsync($"/api/sessions/{created!.Data!.Id}/location", locationRequest);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task UpdateLocation_ShouldReturnNotFound_WhenSessionDoesNotExist()
    {
        var locationRequest = new UpdateLocationRequest("Alice", 14.5, 120.9, null);
        var response = await _client.PutAsJsonAsync("/api/sessions/nonexistent/location", locationRequest);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    #endregion

    #region GET /api/sessions/{id}/locations

    [Fact]
    public async Task GetLocations_ShouldReturnLocations_WhenSessionHasLocations()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/sessions",
            new CreateSessionRequest("Test", "Mon", 60));
        var created = await createResponse.Content.ReadFromJsonAsync<ApiResponse<SessionResponse>>();
        var sessionId = created!.Data!.Id;

        await _client.PutAsJsonAsync($"/api/sessions/{sessionId}/location",
            new UpdateLocationRequest("Alice", 14.5, 120.9, null));
        await _client.PutAsJsonAsync($"/api/sessions/{sessionId}/location",
            new UpdateLocationRequest("Bob", 14.6, 121.0, null));

        var response = await _client.GetAsync($"/api/sessions/{sessionId}/locations");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<List<LocationEntryResponse>>>();
        Assert.True(body!.Success);
        Assert.Equal(2, body.Data!.Count);
    }

    [Fact]
    public async Task GetLocations_ShouldReturnNotFound_WhenSessionDoesNotExist()
    {
        var response = await _client.GetAsync("/api/sessions/nonexistent/locations");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    #endregion

    #region GET /api/sessions/{id}/latest

    [Fact]
    public async Task GetLatestLocation_ShouldReturnLatest_WhenLocationsExist()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/sessions",
            new CreateSessionRequest("Test", "Mon", 60));
        var created = await createResponse.Content.ReadFromJsonAsync<ApiResponse<SessionResponse>>();
        var sessionId = created!.Data!.Id;

        await _client.PutAsJsonAsync($"/api/sessions/{sessionId}/location",
            new UpdateLocationRequest("Alice", 14.5, 120.9, null));

        var response = await _client.GetAsync($"/api/sessions/{sessionId}/latest");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<LocationEntryResponse>>();
        Assert.True(body!.Success);
        Assert.Equal("Alice", body.Data!.UserName);
    }

    #endregion

    #region DELETE /api/sessions/{id}

    [Fact]
    public async Task EndSession_ShouldReturnOk_WhenSessionExists()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/sessions",
            new CreateSessionRequest("Test", "Mon", 60));
        var created = await createResponse.Content.ReadFromJsonAsync<ApiResponse<SessionResponse>>();

        var response = await _client.DeleteAsync($"/api/sessions/{created!.Data!.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task EndSession_ShouldReturnNotFound_WhenSessionDoesNotExist()
    {
        var response = await _client.DeleteAsync("/api/sessions/nonexistent");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    #endregion

    #region GET /api/sessions/join/{token}

    [Fact]
    public async Task JoinByToken_ShouldReturnSession_WhenTokenValid()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/sessions",
            new CreateSessionRequest("Test", "Mon", 60));
        var created = await createResponse.Content.ReadFromJsonAsync<ApiResponse<SessionResponse>>();

        var response = await _client.GetAsync($"/api/sessions/join/{created!.Data!.Token}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ApiResponse<SessionResponse>>();
        Assert.True(body!.Success);
        Assert.Equal(created.Data.Id, body.Data!.Id);
    }

    [Fact]
    public async Task JoinByToken_ShouldReturnNotFound_WhenTokenInvalid()
    {
        var response = await _client.GetAsync("/api/sessions/join/invalid-token");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    #endregion
}
