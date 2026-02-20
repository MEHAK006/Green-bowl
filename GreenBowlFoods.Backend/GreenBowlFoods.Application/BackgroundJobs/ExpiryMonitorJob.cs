using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using GreenBowlFoods.Application.Services;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace GreenBowlFoods.Application.BackgroundJobs
{
    public class ExpiryMonitorJob : BackgroundService
    {
        private readonly ILogger<ExpiryMonitorJob> _logger;
        private readonly IServiceScopeFactory _scopeFactory;

        private static readonly TimeSpan Interval = TimeSpan.FromHours(24);
        private const int ExpiryWindowDays = 30;

        public ExpiryMonitorJob(
            ILogger<ExpiryMonitorJob> logger,
            IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Expiry Monitor Job started");

            // Optional: small startup delay to allow app to fully boot
            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var inventoryService = scope.ServiceProvider.GetRequiredService<InventoryService>();

                    var expiringItems = await inventoryService.GetExpiringItemsAsync(ExpiryWindowDays);

                    if (expiringItems.Count > 0)
                    {
                        _logger.LogWarning(
                            "ExpiryMonitorJob: {Count} items expiring within {Days} days",
                            expiringItems.Count,
                            ExpiryWindowDays
                        );

                        // TODO: NotificationService.SendExpiryAlerts(expiringItems);
                    }
                    else
                    {
                        _logger.LogInformation("ExpiryMonitorJob: No expiring items found");
                    }
                }
                catch (OperationCanceledException)
                {
                    // Graceful shutdown
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "ExpiryMonitorJob failed");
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

            _logger.LogInformation("Expiry Monitor Job stopped");
        }
    }
}
