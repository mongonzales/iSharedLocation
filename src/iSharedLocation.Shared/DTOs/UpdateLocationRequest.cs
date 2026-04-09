namespace iSharedLocation.Shared.DTOs;

public record UpdateLocationRequest(string UserName, double Latitude, double Longitude, double? Accuracy);
