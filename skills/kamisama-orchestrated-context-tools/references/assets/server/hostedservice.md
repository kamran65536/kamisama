# Periodic hosted service

Replace `IPollItems` with the daemon’s orchestration contract. Resolve the scoped operation for each run. The polling interval and page size come from `DaemonOptions`.

```csharp
using Microsoft.Extensions.Options;

namespace Example.Daemon.Server.HostedServices;

internal sealed class PollItemsHostedService(IServiceProvider services, IOptions<DaemonOptions> options)
    : PeriodicBackgroundService(services, TimeSpan.FromSeconds(Math.Max(1, options.Value.PollingIntervalSeconds)))
{
    protected override Task SafeHandleJobAsync(IServiceProvider scopedServiceProvider, CancellationToken stoppingToken)
        => scopedServiceProvider.GetRequiredService<IPollItems>()
            .PollAsync(Math.Max(1, options.Value.PageSize), stoppingToken);
}
```

The base class creates a scope for each iteration and passes the host cancellation token to the operation.

```csharp
namespace Example.Daemon.Server.HostedServices;

public abstract class PeriodicBackgroundService(IServiceProvider serviceProvider, TimeSpan interval) : BackgroundService
{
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
                if (delay > TimeSpan.Zero)
                    await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                serviceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(GetType())
                    .LogError(ex, "Background service {ServiceName} encountered an error.", GetType().Name);
            }
        }
    }

    protected abstract Task SafeHandleJobAsync(IServiceProvider scopedServiceProvider, CancellationToken stoppingToken);
}
```
