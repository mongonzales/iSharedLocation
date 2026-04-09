namespace iSharedLocation.Shared.DTOs;

public record CreateSessionRequest(string Name, string CreatorName, int? ExpiresInMinutes = 60);
