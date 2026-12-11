using FreshCart.Common.Constants;
using FreshCart.IService.Shopping;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FreshCart.Service.Shopping;
public sealed class ProductAlertWorker(IServiceScopeFactory scopes, ILogger<ProductAlertWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var service = scope.ServiceProvider.GetRequiredService<IProductAlertService>();
                for (var index = 0; index < ProductAlertPolicy.BatchSize && await service.ProcessNextAsync(stoppingToken); index++)
                {
                }
            }
            catch (OperationCanceledException)when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Product alert checks failed.");
            }

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(ProductAlertPolicy.PollSeconds), stoppingToken);
            }
            catch (OperationCanceledException)when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }
}
