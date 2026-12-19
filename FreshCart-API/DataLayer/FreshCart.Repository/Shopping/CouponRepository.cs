using FreshCart.Common.Contracts;
using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;
using System.Data;

namespace FreshCart.Repository.Shopping;

public class CouponRepository : ICouponRepository
{
    public async Task<IReadOnlyList<Entities.Shopping.CouponOfferCandidate>> GetOfferCandidatesAsync(IUnitOfWork unitOfWork)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Shopping.CouponOfferCandidate>(
            StoredProcedures.CouponsGetOfferCandidates,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Shopping.Coupon>> GetAllAsync(IUnitOfWork unitOfWork)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Shopping.Coupon>(
            StoredProcedures.CouponsGetAll,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Shopping.Coupon?> GetByCodeAsync(IUnitOfWork unitOfWork, string code)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Shopping.Coupon>(
            StoredProcedures.CouponsGetByCode,
            new
            {
                Code = code
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Shopping.Coupon?> GetByIdAsync(IUnitOfWork unitOfWork, Guid couponId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Shopping.Coupon>(
            StoredProcedures.CouponsGetById,
            new
            {
                CouponId = couponId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Shopping.Coupon coupon, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.CouponsCreate,
            new
            {
                coupon.Id,
                coupon.ShopId,
                coupon.Code,
                coupon.DiscountType,
                coupon.DiscountValue,
                coupon.MinimumOrder,
                coupon.StartsAt,
                coupon.EndsAt,
                coupon.UsageLimit,
                coupon.IsActive,
                CreatedBy = actorUserId
            });
    }

    public async Task<bool> UpdateAsync(IUnitOfWork unitOfWork, Entities.Shopping.Coupon coupon, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.CouponsUpdate,
            new
            {
                coupon.Id,
                coupon.ShopId,
                coupon.Code,
                coupon.DiscountType,
                coupon.DiscountValue,
                coupon.MinimumOrder,
                coupon.StartsAt,
                coupon.EndsAt,
                coupon.UsageLimit,
                coupon.IsActive,
                UpdatedBy = actorUserId
            });
    }

    public async Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid couponId, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.CouponsSoftDelete,
            new
            {
                CouponId = couponId,
                DeletedBy = actorUserId
            });
    }

    public Task<PageResult<Entities.Shopping.CouponPageRecord>> GetPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid? managedByUserId, bool? isActive)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Shopping.CouponPageRecord>(unitOfWork, StoredProcedures.CouponsGetPage, page, new { ManagedByUserId = managedByUserId, IsActive = isActive });
    }
}
