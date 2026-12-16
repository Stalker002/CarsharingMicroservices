namespace TelematicsService.Application.Options;

public class TelematicsOptions
{
    public const string SectionName = "Telematics";

    public int OnlineTimeoutSeconds { get; set; } = 90;
    public int DefaultTelemetryIntervalSeconds { get; set; } = 10;
    public bool UseInMemoryStorage { get; set; }
    public bool SeedDefaultTestDevice { get; set; }
    public string DefaultTestDeviceKey { get; set; } = "esp32-test-001";
    public Guid? DefaultTestCarId { get; set; }
}
