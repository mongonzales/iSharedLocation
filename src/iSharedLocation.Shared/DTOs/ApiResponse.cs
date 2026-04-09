namespace iSharedLocation.Shared.DTOs;

public record ApiResponse<T>(bool Success, T? Data, string? Error = null);
public record ApiResponse(bool Success, string? Error = null);
