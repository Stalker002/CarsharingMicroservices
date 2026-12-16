using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TelematicsService.Infrastructure.Migrations;

[DbContext(typeof(TelematicsDbContext))]
[Migration("20260524162000_InitialCreate")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "DeviceCommands",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                DeviceId = table.Column<Guid>(type: "uuid", nullable: false),
                Type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                PayloadJson = table.Column<string>(type: "jsonb", nullable: false),
                Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DeliveredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                AcknowledgedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                ExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                AckMessage = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DeviceCommands", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "DeviceStates",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                DeviceId = table.Column<Guid>(type: "uuid", nullable: false),
                CarId = table.Column<Guid>(type: "uuid", nullable: true),
                LastTelemetryPacketId = table.Column<Guid>(type: "uuid", nullable: true),
                LastLatitude = table.Column<double>(type: "double precision", nullable: true),
                LastLongitude = table.Column<double>(type: "double precision", nullable: true),
                LastSpeedKmh = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: true),
                GpsFix = table.Column<bool>(type: "boolean", nullable: false),
                LastSeenAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DeviceStates", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "TelematicsDevices",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                DeviceKeyHash = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                CarId = table.Column<Guid>(type: "uuid", nullable: true),
                Name = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: true),
                Protocol = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                LastSeenAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TelematicsDevices", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "TelemetryPackets",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                DeviceId = table.Column<Guid>(type: "uuid", nullable: false),
                CarId = table.Column<Guid>(type: "uuid", nullable: true),
                DeviceTimestampUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                ReceivedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Latitude = table.Column<double>(type: "double precision", nullable: true),
                Longitude = table.Column<double>(type: "double precision", nullable: true),
                GpsSpeedKmh = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: true),
                HeadingDegrees = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                AltitudeMeters = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: true),
                Satellites = table.Column<int>(type: "integer", nullable: true),
                Hdop = table.Column<decimal>(type: "numeric(6,2)", precision: 6, scale: 2, nullable: true),
                GpsFix = table.Column<bool>(type: "boolean", nullable: false),
                BatteryVoltage = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: true),
                FuelLevelPercent = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                OdometerKm = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: true),
                GsmSignalLevel = table.Column<int>(type: "integer", nullable: true),
                CanSpeedKmh = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: true),
                IgnitionOn = table.Column<bool>(type: "boolean", nullable: true),
                RawPayloadJson = table.Column<string>(type: "jsonb", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TelemetryPackets", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_DeviceCommands_DeviceId_Status",
            table: "DeviceCommands",
            columns: new[] { "DeviceId", "Status" });

        migrationBuilder.CreateIndex(
            name: "IX_DeviceCommands_ExpiresAtUtc",
            table: "DeviceCommands",
            column: "ExpiresAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_DeviceStates_CarId",
            table: "DeviceStates",
            column: "CarId",
            unique: true,
            filter: "\"CarId\" IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_DeviceStates_DeviceId",
            table: "DeviceStates",
            column: "DeviceId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TelematicsDevices_CarId",
            table: "TelematicsDevices",
            column: "CarId",
            unique: true,
            filter: "\"CarId\" IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_TelematicsDevices_DeviceKeyHash",
            table: "TelematicsDevices",
            column: "DeviceKeyHash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TelemetryPackets_CarId",
            table: "TelemetryPackets",
            column: "CarId");

        migrationBuilder.CreateIndex(
            name: "IX_TelemetryPackets_DeviceId",
            table: "TelemetryPackets",
            column: "DeviceId");

        migrationBuilder.CreateIndex(
            name: "IX_TelemetryPackets_ReceivedAtUtc",
            table: "TelemetryPackets",
            column: "ReceivedAtUtc");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "DeviceCommands");
        migrationBuilder.DropTable(name: "DeviceStates");
        migrationBuilder.DropTable(name: "TelematicsDevices");
        migrationBuilder.DropTable(name: "TelemetryPackets");
    }
}
