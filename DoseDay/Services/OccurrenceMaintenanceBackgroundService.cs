using DoseDay.Services.Interfaces;

namespace DoseDay.Services;

public class OccurrenceMaintenanceBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<OccurrenceMaintenanceBackgroundService> _logger;

    public OccurrenceMaintenanceBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<OccurrenceMaintenanceBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var maintenance = scope.ServiceProvider
                    .GetRequiredService<IOccurrenceMaintenanceService>();

                await maintenance.RunAsync();
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Error durante el mantenimiento de ocurrencias.");
            }

            try
            {
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }
}