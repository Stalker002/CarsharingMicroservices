namespace TelematicsService.Domain.Enums;

public enum DeviceCommandStatus
{
    Pending = 1,
    Delivered = 2,
    Acknowledged = 3,
    Failed = 4,
    Expired = 5
}
