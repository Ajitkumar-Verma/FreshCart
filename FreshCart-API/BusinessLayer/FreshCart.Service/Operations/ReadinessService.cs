using FreshCart.Common.Persistence;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Configuration;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Operations;
using FreshCart.IService.Operations;
using FreshCart.IService.Orders;
using Microsoft.Extensions.Options;

namespace FreshCart.Service.Operations;
public sealed class ReadinessService(
    ICoreServices coreServices,
    IReadinessRepository readiness,
    IShopRepository shops,
    IRazorpayGateway gateway,
    IOptions<RazorpayOptions> razorpay,
    IOptions<SmtpOptions> smtp,
    IOptions<PasswordRecoveryOptions> recovery,
    IOptions<EmailVerificationOptions> verification,
    IOptions<DataProtectionKeyOptions> keys
)
    : ServiceBase(coreServices), IReadinessService
{
    public async Task<bool> IsReadyAsync()
    {
        try
        {
            await using var unitOfWork = await InitialiseUnitOfWork();

            return await readiness.CanConnectAsync(unitOfWork) && await readiness.IsSchemaReadyAsync(unitOfWork);
        }
        catch
        {
            return false;
        }
    }

    public async Task<DTOs.Operations.ReadinessReport> GetAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin)
    {
        await using var unitOfWork = await TryInitialiseUnitOfWorkAsync();

        if (!isPlatformAdmin)
        {
            Guard.ThrowIf<ServiceUnavailableAppException>(unitOfWork is null, AppErrorCodes.ApplicationNotReady);

            Guard.ThrowIf<ForbiddenAppException>(!shopId.HasValue || !await shops.CanManageMembershipsAsync(unitOfWork!, shopId.Value, actorUserId), AppErrorCodes.Forbidden);
        }

        var checks = new List<Entities.Operations.ReadinessCheck>();
        var database = false;
        var schema = false;
        if (unitOfWork is not null)
        {
            try
            {
                database = await readiness.CanConnectAsync(unitOfWork);
                if (database)
                {
                    schema = await readiness.IsSchemaReadyAsync(unitOfWork);
                }
            }
            catch
            { /* Report unavailable infrastructure without disclosing connection details. */
            }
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
        {
            checks.Add(new Entities.Operations.ReadinessCheck
            {
                Key = ReadinessKeys.IdentityIndexes,
                Ready = await readiness.AreIdentityIndexesReadyAsync(unitOfWork!)
            });
        }

        if (shopId.HasValue && database && schema)
        {
            Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageMembershipsAsync(unitOfWork!, shopId.Value, actorUserId), AppErrorCodes.Forbidden);

            var shop = await readiness.GetShopAsync(unitOfWork!, shopId.Value);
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

        var report = new Entities.Operations.ReadinessReport
        {
            Ready = checks.Where(check => check.Required).All(check => check.Ready),
            RuntimeVersion = Environment.Version.ToString(),
            Checks = checks
        };

        return Mapper.Map<Entities.Operations.ReadinessReport, DTOs.Operations.ReadinessReport>(report);
    }

    /// <summary>Opens a unit of work, or returns null when the database cannot be reached.</summary>
    /// <returns>The unit of work, or null when it could not be opened.</returns>
    private async Task<IUnitOfWork?> TryInitialiseUnitOfWorkAsync()
    {
        try
        {
            return await InitialiseUnitOfWork();
        }
        catch
        {
            return null;
        }
    }
}
