using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Tax;
public interface ITaxRepository
{
    /// <summary>Reads the active tax configuration for one product.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Tax.ProductTaxSettings?> GetProductAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Reads the parent product tax configuration for one variant.</summary>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Tax.ProductTaxSettings?> GetProductByVariantAsync(Guid variantId, CancellationToken cancellationToken = default);

    /// <summary>Reads one branch tax configuration.</summary>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Tax.BranchTaxSettings?> GetBranchAsync(Guid branchId, CancellationToken cancellationToken = default);

    /// <summary>Creates one product tax configuration.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateProductAsync(Guid productId, Entities.Tax.ProductTaxConfiguration request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one product tax configuration.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task UpdateProductAsync(Guid productId, Entities.Tax.ProductTaxConfiguration request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates one branch tax configuration.</summary>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateBranchAsync(Guid branchId, Entities.Tax.BranchTaxConfiguration request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one branch tax configuration.</summary>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task UpdateBranchAsync(Guid branchId, Entities.Tax.BranchTaxConfiguration request, Guid actorUserId, CancellationToken cancellationToken = default);
}
