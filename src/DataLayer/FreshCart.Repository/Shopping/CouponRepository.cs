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
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CouponsGetOfferCandidates, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Shopping.CouponOfferCandidate>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Shopping.Coupon>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CouponsGetAll, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Shopping.Coupon>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<Entities.Shopping.Coupon?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CouponsGetByCode, parameters: new { Code = code }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Shopping.Coupon>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Shopping.Coupon?> GetByIdAsync(Guid couponId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CouponsGetById, parameters: new { CouponId = couponId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Shopping.Coupon>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Shopping.Coupon> CreateAsync(Entities.Shopping.Coupon coupon, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CouponsCreate, parameters: new { coupon.Id, coupon.ShopId, coupon.Code, coupon.DiscountType, coupon.DiscountValue, coupon.MinimumOrder, coupon.StartsAt, coupon.EndsAt, coupon.UsageLimit, coupon.IsActive, CreatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<Entities.Shopping.Coupon>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Shopping.Coupon?> UpdateAsync(Entities.Shopping.Coupon coupon, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CouponsUpdate, parameters: new { coupon.Id, coupon.ShopId, coupon.Code, coupon.DiscountType, coupon.DiscountValue, coupon.MinimumOrder, coupon.StartsAt, coupon.EndsAt, coupon.UsageLimit, coupon.IsActive, UpdatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Shopping.Coupon>(command);
        }, cancellationToken);
    }

    public async Task<bool> SoftDeleteAsync(Guid couponId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CouponsSoftDelete, parameters: new { CouponId = couponId, DeletedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }
}
