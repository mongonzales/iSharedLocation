namespace iSharedLocation.Shared.Models;

public class LocationEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public string UserName { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? Accuracy { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
