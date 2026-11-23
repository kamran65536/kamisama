using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace KamiSama.Extensions.Hosting;

/// <summary>
/// Periodic Background Service
/// </summary>
/// <param name="serviceProvider"></param>
/// <param name="interval"></param>
public abstract class PeriodicBackgroundService(IServiceProvider serviceProvider, TimeSpan interval) : BackgroundService
{
    /// <summary>
    /// main execution loop
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var startedAt = DateTime.UtcNow;
            try
            {
                using var scope = serviceProvider.CreateScope();
                await SafeHandleJobAsync(scope.ServiceProvider, stoppingToken);
                var delay = interval - (DateTime.UtcNow - startedAt);
                if (delay > TimeSpan.Zero) await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception ex)
            {
                serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(GetType())
                    .LogError(ex, "Background service {ServiceName} encountered an error.", GetType().Name);
            }
        }
    }
    /// <summary>
    /// Job handler (periodic task) safe method that should be implemented by service user
    /// </summary>
    protected abstract Task SafeHandleJobAsync(IServiceProvider scopedServiceProvider, CancellationToken stoppingToken);
}
