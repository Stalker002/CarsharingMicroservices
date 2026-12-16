using TelematicsService.Domain.Entities;
using TelematicsService.Domain.Enums;

namespace TelematicsService.Tests;

public class DomainEntityTests
{
    [Fact]
    public void TelematicsDevice_CreateAndAssignCar_Succeeds()
    {
        var result = TelematicsDevice.Create("abc123hash", "ESP32 Unit", TelematicsDeviceProtocol.Http, Guid.Empty);
        Assert.True(result.IsSuccess);
        Assert.Null(result.Value!.CarId);
        Assert.Equal(TelematicsDeviceStatus.Active, result.Value.Status);

        var carId = Guid.NewGuid();
        var assignResult = result.Value.AssignCar(carId);
        Assert.True(assignResult.IsSuccess);
        Assert.Equal(carId, result.Value.CarId);

        Assert.False(result.Value.AssignCar(Guid.Empty).IsSuccess);
    }

    [Fact]
    public void TelemetryPacket_Create_ValidatesCoordinatesAndGpsFix()
    {
        var now = DateTimeOffset.UtcNow;

        var missingCoordsWhenFix = TelemetryPacket.Create(
            Guid.NewGuid(),
            null,
            now,
            now,
            latitude: null,
            longitude: null,
            gpsSpeedKmh: 0m,
            headingDegrees: null,
            altitudeMeters: null,
            satellites: 5,
            hdop: 1.0m,
            gpsFix: true,
            batteryVoltage: 12.5m,
            fuelLevelPercent: 80m,
            odometerKm: 1000m,
            gsmSignalLevel: 20,
            canSpeedKmh: 0m,
            ignitionOn: true,
            rawPayload: new { test = 1 });

        Assert.False(missingCoordsWhenFix.IsSuccess);

        var invalidRange = TelemetryPacket.Create(
            Guid.NewGuid(),
            null,
            now,
            now,
            latitude: 95.0,
            longitude: -200.0,
            gpsSpeedKmh: -1m,
            headingDegrees: null,
            altitudeMeters: null,
            satellites: -1,
            hdop: null,
            gpsFix: true,
            batteryVoltage: -5m,
            fuelLevelPercent: null,
            odometerKm: null,
            gsmSignalLevel: null,
            canSpeedKmh: null,
            ignitionOn: null,
            rawPayload: new { test = 2 });

        Assert.False(invalidRange.IsSuccess);

        var valid = TelemetryPacket.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            now,
            now,
            latitude: 53.9023,
            longitude: 27.5619,
            gpsSpeedKmh: 45.2m,
            headingDegrees: 90m,
            altitudeMeters: 215m,
            satellites: 9,
            hdop: 1.1m,
            gpsFix: true,
            batteryVoltage: 13.8m,
            fuelLevelPercent: 72.5m,
            odometerKm: 12345.6m,
            gsmSignalLevel: 22,
            canSpeedKmh: 46m,
            ignitionOn: true,
            rawPayload: new { ok = true });

        Assert.True(valid.IsSuccess);
        Assert.Equal(13.8m, valid.Value!.BatteryVoltage);
    }

    [Fact]
    public void DeviceCommand_Lifecycle_DeliverAndAcknowledge()
    {
        var now = DateTimeOffset.UtcNow;
        var cmdResult = DeviceCommand.Create(
            Guid.NewGuid(),
            DeviceCommandType.LockDoors,
            "{}",
            now,
            now.AddMinutes(5));

        Assert.True(cmdResult.IsSuccess);
        var cmd = cmdResult.Value!;
        Assert.Equal(DeviceCommandStatus.Pending, cmd.Status);

        cmd.MarkDelivered(now.AddSeconds(1));
        Assert.Equal(DeviceCommandStatus.Delivered, cmd.Status);

        var ack = cmd.Acknowledge(true, "Doors locked", now.AddSeconds(2));
        Assert.True(ack.IsSuccess);
        Assert.Equal(DeviceCommandStatus.Acknowledged, cmd.Status);

        var doubleAck = cmd.Acknowledge(false, "Late", now.AddSeconds(3));
        Assert.False(doubleAck.IsSuccess);
    }
}
