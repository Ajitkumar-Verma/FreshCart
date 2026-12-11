using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;
using System.Data;

namespace FreshCart.Repository.Shopping;
public sealed class CouponRepository(IUnitOfWork unitOfWork) : ICouponRepository
{
    public async Task<IReadOnlyList<Entities.Shopping.CouponOfferCandidate>> GetOfferCandidatesAsync(CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.CouponsGetOfferCandidates,
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Shopping.CouponOfferCandidate>(command)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Shopping.Coupon>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.CouponsGetAll,
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Shopping.Coupon>(command)).AsList();
    }

    public async Task<Entities.Shopping.Coupon?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.CouponsGetByCode,
            parameters: new
            {
                Code = code
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Shopping.Coupon>(command);
    }

    public async Task<Entities.Shopping.Coupon?> GetByIdAsync(Guid couponId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.CouponsGetById,
            parameters: new
            {
                CouponId = couponId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Shopping.Coupon>(command);
    }

    public async Task<bool> CreateAsync(Entities.Shopping.Coupon coupon, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.CouponsCreate,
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
            },
            cancellationToken
        );
    }

    public async Task<bool> UpdateAsync(Entities.Shopping.Coupon coupon, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.CouponsUpdate,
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
            },
            cancellationToken
        );
    }

    public async Task<bool> SoftDeleteAsync(Guid couponId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.CouponsSoftDelete,
            new
            {
                CouponId = couponId,
                DeletedBy = actorUserId
            },
            cancellationToken
        );
    }
}
