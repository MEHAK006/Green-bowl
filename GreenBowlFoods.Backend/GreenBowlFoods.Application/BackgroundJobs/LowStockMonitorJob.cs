using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using GreenBowlFoods.Application.Services;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace GreenBowlFoods.Application.BackgroundJobs
{
    public class LowStockMonitorJob : BackgroundService
    {
        private readonly ILogger<LowStockMonitorJob> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        private static readonly TimeSpan Interval = TimeSpan.FromHours(6);

        public LowStockMonitorJob(
            ILogger<LowStockMonitorJob> logger,
            IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Low Stock Monitor Job started");

            // Optional startup delay
            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var inventoryService = scope.ServiceProvider.GetRequiredService<InventoryService>();

                    var lowStockItems = await inventoryService.GetLowStockItemsAsync(threshold: 10m);

                    if (lowStockItems.Count > 0)
                    {
                        _logger.LogWarning(
                            "LowStockMonitorJob: {Count} low stock items detected",
                            lowStockItems.Count
                        );

                        // TODO: NotificationService.SendLowStockAlerts(lowStockItems);
                    }
                    else
                    {
                        _logger.LogInformation("LowStockMonitorJob: Stock levels healthy");
                    }
                }
                catch (OperationCanceledException)
                {
                    // Graceful shutdown
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "LowStockMonitorJob failed");
                }

                try
                {
                    await Task.Delay(Interval, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }

            _logger.LogInformation("Low Stock Monitor Job stopped");
        }
    }
}
