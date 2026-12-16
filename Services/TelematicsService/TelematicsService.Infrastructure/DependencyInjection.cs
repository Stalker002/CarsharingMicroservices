using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TelematicsService.Application.Interfaces;
using TelematicsService.Application.Options;
using TelematicsService.Infrastructure.Messaging;
using TelematicsService.Infrastructure.Options;
using TelematicsService.Infrastructure.Repositories;
using TelematicsService.Infrastructure.Security;

namespace TelematicsService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddTelematicsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var telematicsSection = configuration.GetSection(TelematicsOptions.SectionName);
        var useInMemoryStorage = bool.TryParse(telematicsSection["UseInMemoryStorage"], out var inMemoryFlag) && inMemoryFlag;

        var rabbitSection = configuration.GetSection(RabbitMqOptions.SectionName);
        var rabbitEnabled = !bool.TryParse(rabbitSection["Enabled"], out var parsedRabbitEnabled) || parsedRabbitEnabled;

        services.Configure<RabbitMqOptions>(options =>
        {
            options.Enabled = rabbitEnabled;
            options.Host = rabbitSection["Host"] ?? "localhost";
            options.User = rabbitSection["User"] ?? "guest";
            options.Password = rabbitSection["Password"] ?? "guest";
        });

        if (useInMemoryStorage)
        {
            services.AddSingleton<ITelematicsRepository, InMemoryTelematicsRepository>();
        }
        else
        {
            services.AddDbContext<TelematicsDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("TelematicsDb")));

            services.AddScoped<ITelematicsRepository, TelematicsRepository>();
        }

        services.AddSingleton<IDeviceKeyHasher, Sha256DeviceKeyHasher>();

        if (rabbitEnabled)
        {
            services.AddScoped<ITelematicsEventPublisher, MassTransitTelematicsEventPublisher>();
            services.AddMassTransit(x =>
            {
                x.UsingRabbitMq((context, cfg) =>
                {
                    var rabbitMqOptions = context.GetRequiredService<IOptions<RabbitMqOptions>>().Value;
                    cfg.Host(rabbitMqOptions.Host, "/", h =>
                    {
                        h.Username(rabbitMqOptions.User);
                        h.Password(rabbitMqOptions.Password);
                    });
                });
            });
        }
        else
        {
            services.AddScoped<ITelematicsEventPublisher, LoggingTelematicsEventPublisher>();
        }

        return services;
    }
}
