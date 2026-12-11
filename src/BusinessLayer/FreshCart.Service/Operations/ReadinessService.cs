using Microsoft.Extensions.Configuration;
using FreshCart.Common.Persistence;
using FreshCart.Service.Common;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Configuration;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Operations;
using FreshCart.IService.Operations;
using FreshCart.IService.Orders;
using Microsoft.Extensions.Options;

namespace FreshCart.Service.Operations;
public sealed class ReadinessService(
    IReadinessRepository readiness,
    IShopRepository shops,
    IRazorpayGateway gateway,
    IOptions<RazorpayOptions> razorpay,
    IOptions<SmtpOptions> smtp,
    IOptions<PasswordRecoveryOptions> recovery,
    IOptions<EmailVerificationOptions> verification,
    IOptions<DataProtectionKeyOptions> keys,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IReadinessService
{
    public async Task<bool> IsReadyAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await InitialiseUnitOfWork(cancellationToken);

            return await readiness.CanConnectAsync(cancellationToken) && await readiness.IsSchemaReadyAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return false;
        }
    }

    public async Task<Entities.Operations.ReadinessReport> GetAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default)
    {
        if (!isPlatformAdmin && (!shopId.HasValue || !await shops.CanManageMembershipsAsync(shopId.Value, actorUserId, cancellationToken)))
            throw new ForbiddenAppException();
        var checks = new List<Entities.Operations.ReadinessCheck>();
        var database = false;
        var schema = false;
        try
        {
            await InitialiseUnitOfWork(cancellationToken);

            database = await readiness.CanConnectAsync(cancellationToken);
            if (database)
                schema = await readiness.IsSchemaReadyAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        { /* Report unavailable infrastructure without disclosing connection details. */
        }

        checks.Add(new Entities.Operations.ReadinessCheck
        {
            Key = ReadinessKeys.Database,
            Ready = database,
            Required = true
        });
        checks.Add(new Entities.Operations.ReadinessCheck
        {
            Key = ReadinessKeys.Schema,
            Ready = schema,
            Required = true
        });
        checks.Add(new Entities.Operations.ReadinessCheck
        {
            Key = ReadinessKeys.OnlinePayment,
            Ready = gateway.GetAvailability().RazorpayAvailable
        });
        checks.Add(new Entities.Operations.ReadinessCheck
        {
            Key = ReadinessKeys.Webhook,
            Ready = !string.IsNullOrWhiteSpace(razorpay.Value.WebhookSecret)
        });
        checks.Add(new Entities.Operations.ReadinessCheck
        {
            Key = ReadinessKeys.Email,
            Ready = !string.IsNullOrWhiteSpace(smtp.Value.Host) && !string.IsNullOrWhiteSpace(smtp.Value.FromAddress)
        });
        checks.Add(new Entities.Operations.ReadinessCheck
        {
            Key = ReadinessKeys.PasswordRecovery,
            Ready = !string.IsNullOrWhiteSpace(recovery.Value.ResetUrl)
        });
        checks.Add(new Entities.Operations.ReadinessCheck
        {
            Key = ReadinessKeys.KeyStorage,
            Ready = !string.IsNullOrWhiteSpace(keys.Value.KeyDirectory)
        });
        checks.Add(new Entities.Operations.ReadinessCheck
        {
            Key = ReadinessKeys.EmailVerification,
            Ready = !string.IsNullOrWhiteSpace(verification.Value.VerifyUrl)
        });
        if (isPlatformAdmin && database && schema)
            checks.Add(new Entities.Operations.ReadinessCheck
            {
                Key = ReadinessKeys.IdentityIndexes,
                Ready = await readiness.AreIdentityIndexesReadyAsync(cancellationToken)
            });
        if (shopId.HasValue && database && schema)
        {
            if (!await shops.CanManageMembershipsAsync(shopId.Value, actorUserId, cancellationToken))
                throw new ForbiddenAppException();
            var shop = await readiness.GetShopAsync(shopId.Value, cancellationToken);
            checks.AddRange(new[] { new Entities.Operations.ReadinessCheck
            {
                Key = ReadinessKeys.ShopApproval,
                Ready = shop.Approved,
                Required = true
            }, new Entities.Operations.ReadinessCheck
            {
                Key = ReadinessKeys.Branch,
                Ready = shop.HasBranch,
                Required = true
            }, new Entities.Operations.ReadinessCheck
            {
                Key = ReadinessKeys.Catalog,
                Ready = shop.HasCatalog,
                Required = true
            }, new Entities.Operations.ReadinessCheck
            {
                Key = ReadinessKeys.Inventory,
                Ready = shop.HasStock,
                Required = true
            }, new Entities.Operations.ReadinessCheck
            {
                Key = ReadinessKeys.Delivery,
                Ready = shop.HasDelivery,
                Required = true
            }, new Entities.Operations.ReadinessCheck
            {
                Key = ReadinessKeys.Tax,
                Ready = shop.HasTaxSettings,
                Required = true
            } });
        }

        return new Entities.Operations.ReadinessReport
        {
            Ready = checks.Where(check => check.Required).All(check => check.Ready),
            RuntimeVersion = Environment.Version.ToString(),
            Checks = checks
        };
    }
}
