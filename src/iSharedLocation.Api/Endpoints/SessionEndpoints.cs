using iSharedLocation.Api.Services;
using iSharedLocation.Shared.DTOs;

namespace iSharedLocation.Api.Endpoints;

public static class SessionEndpoints
{
    public static void MapSessionEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/sessions").WithTags("Sessions");

        group.MapPost("/", CreateSession).WithName("CreateSession");
        group.MapGet("/{id}", GetSession).WithName("GetSession");
        group.MapPut("/{id}/location", UpdateLocation).WithName("UpdateLocation");
        group.MapGet("/{id}/locations", GetLocations).WithName("GetLocations");
        group.MapGet("/{id}/latest", GetLatestLocation).WithName("GetLatestLocation");
        group.MapDelete("/{id}", EndSession).WithName("EndSession");
        group.MapGet("/join/{token}", JoinByToken).WithName("JoinByToken");
    }

    private static IResult CreateSession(CreateSessionRequest request, SessionService service)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Results.BadRequest(new ApiResponse(false, "Session name is required"));

        if (string.IsNullOrWhiteSpace(request.CreatorName))
            return Results.BadRequest(new ApiResponse(false, "Creator name is required"));

        var session = service.CreateSession(request.Name, request.CreatorName, request.ExpiresInMinutes);
        var response = MapToResponse(session);
        return Results.Created($"/api/sessions/{session.Id}", new ApiResponse<SessionResponse>(true, response));
    }

    private static IResult GetSession(string id, SessionService service)
    {
        var session = service.GetSession(id);
        if (session is null)
            return Results.NotFound(new ApiResponse(false, "Session not found"));

        return Results.Ok(new ApiResponse<SessionResponse>(true, MapToResponse(session)));
    }

    private static IResult UpdateLocation(string id, UpdateLocationRequest request, SessionService service)
    {
        if (string.IsNullOrWhiteSpace(request.UserName))
            return Results.BadRequest(new ApiResponse(false, "User name is required"));

        if (request.Latitude < -90 || request.Latitude > 90)
            return Results.BadRequest(new ApiResponse(false, "Latitude must be between -90 and 90"));

        if (request.Longitude < -180 || request.Longitude > 180)
            return Results.BadRequest(new ApiResponse(false, "Longitude must be between -180 and 180"));

        var entry = service.AddLocation(id, request.UserName, request.Latitude, request.Longitude, request.Accuracy);
        if (entry is null)
            return Results.NotFound(new ApiResponse(false, "Session not found or inactive"));

        var response = new LocationEntryResponse(entry.Id, entry.UserName, entry.Latitude, entry.Longitude, entry.Accuracy, entry.Timestamp);
        return Results.Ok(new ApiResponse<LocationEntryResponse>(true, response));
    }

    private static IResult GetLocations(string id, SessionService service)
    {
        var session = service.GetSession(id);
        if (session is null)
            return Results.NotFound(new ApiResponse(false, "Session not found"));

        var locations = service.GetLocations(id)
            .Select(l => new LocationEntryResponse(l.Id, l.UserName, l.Latitude, l.Longitude, l.Accuracy, l.Timestamp))
            .ToList();

        return Results.Ok(new ApiResponse<List<LocationEntryResponse>>(true, locations));
    }

    private static IResult GetLatestLocation(string id, string? userName, SessionService service)
    {
        var session = service.GetSession(id);
        if (session is null)
            return Results.NotFound(new ApiResponse(false, "Session not found"));

        var latest = service.GetLatestLocation(id, userName);
        if (latest is null)
            return Results.NotFound(new ApiResponse(false, "No locations found"));

        var response = new LocationEntryResponse(latest.Id, latest.UserName, latest.Latitude, latest.Longitude, latest.Accuracy, latest.Timestamp);
        return Results.Ok(new ApiResponse<LocationEntryResponse>(true, response));
    }

    private static IResult EndSession(string id, SessionService service)
    {
        if (!service.EndSession(id))
            return Results.NotFound(new ApiResponse(false, "Session not found"));

        return Results.Ok(new ApiResponse(true));
    }

    private static IResult JoinByToken(string token, SessionService service)
    {
        var session = service.GetSessionByToken(token);
        if (session is null)
            return Results.NotFound(new ApiResponse(false, "Invalid share link"));

        return Results.Ok(new ApiResponse<SessionResponse>(true, MapToResponse(session)));
    }

    private static SessionResponse MapToResponse(Shared.Models.LocationSession session) =>
        new(session.Id, session.Name, session.Token, session.CreatorName, session.CreatedAt,
            session.ExpiresAt, session.IsActive,
            session.Locations.Select(l => new LocationEntryResponse(l.Id, l.UserName, l.Latitude, l.Longitude, l.Accuracy, l.Timestamp)).ToList());
}
