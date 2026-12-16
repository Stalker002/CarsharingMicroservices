namespace TelematicsService.Domain.Enums;

public enum DeviceCommandType
{
    Ping = 1,
    OpenLock = 2,
    CloseLock = 3,
    SetTelemetryInterval = 4,
    RequestDiagnostics = 5,
    RebootDevice = 6,
    UnlockDoors = 7,
    LockDoors = 8,
    EnableEngine = 9,
    DisableEngine = 10,
    GetState = 11
}
