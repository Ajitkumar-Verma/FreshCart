using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Tax;
public interface ITaxRepository
{
    /// <summary>Reads the active tax configuration for one product.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Tax.ProductTaxSettings?> GetProductAsync(IUnitOfWork unitOfWork, Guid productId);

    /// <summary>Reads the parent product tax configuration for one variant.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="variantId">Variant Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Tax.ProductTaxSettings?> GetProductByVariantAsync(IUnitOfWork unitOfWork, Guid variantId);

    /// <summary>Reads one branch tax configuration.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Tax.BranchTaxSettings?> GetBranchAsync(IUnitOfWork unitOfWork, Guid branchId);

    /// <summary>Creates one product tax configuration.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateProductAsync(IUnitOfWork unitOfWork, Guid productId, Entities.Tax.ProductTaxConfiguration request, Guid actorUserId);

    /// <summary>Updates one product tax configuration.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task UpdateProductAsync(IUnitOfWork unitOfWork, Guid productId, Entities.Tax.ProductTaxConfiguration request, Guid actorUserId);

    /// <summary>Creates one branch tax configuration.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateBranchAsync(IUnitOfWork unitOfWork, Guid branchId, Entities.Tax.BranchTaxConfiguration request, Guid actorUserId);

    /// <summary>Updates one branch tax configuration.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task UpdateBranchAsync(IUnitOfWork unitOfWork, Guid branchId, Entities.Tax.BranchTaxConfiguration request, Guid actorUserId);
}
