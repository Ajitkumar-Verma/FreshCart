using FreshCart.Common.Constants;
using FreshCart.IService.Shopping;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FreshCart.Service.Shopping;
public sealed class LoyaltyWorker(IServiceScopeFactory scopes, ILogger<LoyaltyWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                await scope.ServiceProvider.GetRequiredService<ILoyaltyService>().ProcessDueAsync(stoppingToken);
            }
            catch (OperationCanceledException)when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Reward reconciliation failed.");
            }

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(LoyaltyPolicy.PollSeconds), stoppingToken);
            }
            catch (OperationCanceledException)when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }
}
