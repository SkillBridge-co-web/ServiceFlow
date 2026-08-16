using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using ServiceFlow.Business.Interfaces.Repositories;

namespace ServiceFlow.Web.BackgroundServices
{
    public class OverdueJobBackgroundService
        : BackgroundService
    {
        private readonly IServiceScopeFactory
            _scopeFactory;

        private readonly
            ILogger<OverdueJobBackgroundService>
            _logger;

        public OverdueJobBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<OverdueJobBackgroundService> logger)
        {
            _scopeFactory =
                scopeFactory;

            _logger =
                logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using IServiceScope scope =
                        _scopeFactory.CreateScope();

                    IUnitOfWork unitOfWork =
                        scope.ServiceProvider
                            .GetRequiredService<IUnitOfWork>();

                    DateTime now =
                        DateTime.Now;

                    DateTime today =
                        DateTime.Today;

                    DateTime warrantyLimit =
                        today.AddDays(30);


                    // =================================================
                    // OPTIMIZED DATABASE STATISTICS
                    //
                    // SQL Server performs the COUNT operations.
                    // We do not load all ServiceJobs or related data.
                    // =================================================

                    var statistics =
                        await unitOfWork.ServiceJobs
                            .GetBackgroundStatisticsAsync(
                                now,
                                today,
                                warrantyLimit);


                    // =================================================
                    // RESULTS
                    // =================================================

                    int overdueJobs =
                        statistics.OverdueJobs;

                    int expiredWarranties =
                        statistics.ExpiredWarranties;

                    int expiringSoonWarranties =
                        statistics
                            .ExpiringSoonWarranties;


                    // =================================================
                    // LOG RESULTS
                    // =================================================

                    _logger.LogInformation(
                        "Background check completed. " +
                        "Overdue jobs: {OverdueJobs}, " +
                        "Expired job warranties: {ExpiredWarranties}, " +
                        "Job warranties expiring within 30 days: {ExpiringSoonWarranties}",
                        overdueJobs,
                        expiredWarranties,
                        expiringSoonWarranties);
                }
                catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
                {
                    // Application is shutting down normally.
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Background monitoring service failed.");
                }


                // =====================================================
                // DEMO INTERVAL
                //
                // One minute is intentionally used so the background
                // service can easily be demonstrated during the project.
                // =====================================================

                try
                {
                    await Task.Delay(
                        TimeSpan.FromMinutes(1),
                        stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
}