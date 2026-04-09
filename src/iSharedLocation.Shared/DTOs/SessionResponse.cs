namespace iSharedLocation.Shared.DTOs;

public record SessionResponse(
    string Id,
    string Name,
    string Token,
    string CreatorName,
    DateTime CreatedAt,
    DateTime? ExpiresAt,
    bool IsActive,
    List<LocationEntryResponse> Locations);

public record LocationEntryResponse(
    string Id,
    string UserName,
    double Latitude,
    double Longitude,
    double? Accuracy,
    DateTime Timestamp);
