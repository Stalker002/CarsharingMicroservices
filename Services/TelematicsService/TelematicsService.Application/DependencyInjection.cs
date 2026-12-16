using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TelematicsService.Application.Options;
using TelematicsService.Application.Services;

namespace TelematicsService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddTelematicsApplication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<TelematicsOptions>(options =>
        {
            var section = configuration.GetSection(TelematicsOptions.SectionName);
            if (int.TryParse(section["OnlineTimeoutSeconds"], out var onlineTimeoutSeconds))
            {
                options.OnlineTimeoutSeconds = onlineTimeoutSeconds;
            }

            if (int.TryParse(section["DefaultTelemetryIntervalSeconds"], out var defaultTelemetryIntervalSeconds))
            {
                options.DefaultTelemetryIntervalSeconds = defaultTelemetryIntervalSeconds;
            }

            if (bool.TryParse(section["UseInMemoryStorage"], out var useInMemoryStorage))
            {
                options.UseInMemoryStorage = useInMemoryStorage;
            }

            if (bool.TryParse(section["SeedDefaultTestDevice"], out var seedDefaultTestDevice))
            {
                options.SeedDefaultTestDevice = seedDefaultTestDevice;
            }

            var defaultTestDeviceKey = section["DefaultTestDeviceKey"];
            if (!string.IsNullOrWhiteSpace(defaultTestDeviceKey))
            {
                options.DefaultTestDeviceKey = defaultTestDeviceKey;
            }

            if (Guid.TryParse(section["DefaultTestCarId"], out var defaultTestCarId) && defaultTestCarId != Guid.Empty)
            {
                options.DefaultTestCarId = defaultTestCarId;
            }
        });
        services.AddScoped<TelematicsApplicationService>();
        return services;
    }
}
