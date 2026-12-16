using CarService.Consumers;
using CarService.Options;
using CarService.Services;
using MassTransit;
using Microsoft.Extensions.Options;

namespace CarService;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        builder.Services.AddSingleton<ICarTelemetryStateStore, InMemoryCarTelemetryStateStore>();

        var rabbitSection = builder.Configuration.GetSection(RabbitMqOptions.SectionName);
        var rabbitEnabled = !bool.TryParse(rabbitSection["Enabled"], out var parsedEnabled) || parsedEnabled;

        builder.Services.Configure<RabbitMqOptions>(options =>
        {
            options.Enabled = rabbitEnabled;
            options.Host = rabbitSection["Host"] ?? "localhost";
            options.User = rabbitSection["User"] ?? "guest";
            options.Password = rabbitSection["Password"] ?? "guest";
        });

        if (rabbitEnabled)
        {
            builder.Services.AddMassTransit(x =>
            {
                x.AddConsumer<TelemetryReceivedConsumer>();

                x.UsingRabbitMq((context, cfg) =>
                {
                    var rabbitMq = context.GetRequiredService<IOptions<RabbitMqOptions>>().Value;
                    cfg.Host(rabbitMq.Host, "/", h =>
                    {
                        h.Username(rabbitMq.User);
                        h.Password(rabbitMq.Password);
                    });

                    cfg.ReceiveEndpoint("carservice-telemetry-received", e =>
                    {
                        e.ConfigureConsumer<TelemetryReceivedConsumer>(context);
                    });
                });
            });
        }

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}
