using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using TelematicsService.Application;
using TelematicsService.Application.Options;
using TelematicsService.Application.Services;
using TelematicsService.Infrastructure;
using TelematicsService.Infrastructure.Database;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddTelematicsApplication(builder.Configuration);
builder.Services.AddTelematicsInfrastructure(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

using (var scope = app.Services.CreateScope())
{
    var telematicsOptions = scope.ServiceProvider.GetRequiredService<IOptions<TelematicsOptions>>().Value;
    var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("TelematicsStartup");

    if (telematicsOptions.UseInMemoryStorage)
    {
        logger.LogWarning("TelematicsService running in InMemory mode (PostgreSQL persistence disabled).");
    }
    else
    {
        await DatabaseBootstrapper.EnsureDatabaseExistsAsync(
            app.Configuration.GetConnectionString("TelematicsDb"));

        var dbContext = scope.ServiceProvider.GetRequiredService<TelematicsDbContext>();
        await dbContext.Database.MigrateAsync();
        logger.LogInformation("TelematicsService connected to PostgreSQL database.");
    }

    var appService = scope.ServiceProvider.GetRequiredService<TelematicsApplicationService>();
    await appService.EnsureDefaultTestDeviceAsync(CancellationToken.None);
}

app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program;
