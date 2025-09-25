using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PickDropVan.Data;

namespace PickDropVan.Services
{
    public class NotificationCleanupService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<NotificationCleanupService> _logger;
        private readonly TimeSpan _cleanupInterval = TimeSpan.FromMinutes(1); // Check every minute

        public NotificationCleanupService(
            IServiceScopeFactory scopeFactory,
            ILogger<NotificationCleanupService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Notification Cleanup Service is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CleanupExpiredNotificationsAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while cleaning up expired notifications.");
                }

                await Task.Delay(_cleanupInterval, stoppingToken);
            }

            _logger.LogInformation("Notification Cleanup Service is stopping.");
        }

        private async Task CleanupExpiredNotificationsAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            // Update expired notifications status
            var now = DateTime.UtcNow;
            int affectedRows = 0;

            try
            {
                // EF Core query to find and update expired notifications
                var expiredNotifications = await dbContext.Notifications
                    .Where(n => n.Status == "Active" && n.ExpiryTime < now)
                    .ToListAsync();

                if (expiredNotifications.Any())
                {
                    foreach (var notification in expiredNotifications)
                    {
                        notification.Status = "Expired";
                    }

                    affectedRows = await dbContext.SaveChangesAsync();
                }

                // SQL Server specific approach for efficiency
                try
                {
                    // Direct SQL command instead of stored procedure
                    await dbContext.Database.ExecuteSqlRawAsync(
                        "UPDATE Notifications SET Status = 'Expired' WHERE Status = 'Active' AND ExpiryTime < GETUTCDATE()");
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "SQL update for expired notifications failed. Using EF Core approach only.");
                }

                if (affectedRows > 0)
                {
                    _logger.LogInformation($"Marked {affectedRows} expired notifications as 'Expired'.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating expired notifications.");
                throw;
            }
        }
    }
} 