using FreshCart.Common.Tax;

namespace FreshCart.IRepository.Tax;

public interface ITaxRepository
{
    /// <summary>Reads the active tax configuration for one product.</summary>
    Task<ProductTaxSettings?> GetProductAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Reads the parent product tax configuration for one variant.</summary>
    Task<ProductTaxSettings?> GetProductByVariantAsync(Guid variantId, CancellationToken cancellationToken = default);

    /// <summary>Reads one branch tax configuration.</summary>
    Task<BranchTaxSettings?> GetBranchAsync(Guid branchId, CancellationToken cancellationToken = default);

    /// <summary>Creates one product tax configuration.</summary>
    Task<ProductTaxSettings> CreateProductAsync(Guid productId, ProductTaxRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one product tax configuration.</summary>
    Task<ProductTaxSettings> UpdateProductAsync(Guid productId, ProductTaxRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates one branch tax configuration.</summary>
    Task<BranchTaxSettings> CreateBranchAsync(Guid branchId, BranchTaxRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one branch tax configuration.</summary>
    Task<BranchTaxSettings> UpdateBranchAsync(Guid branchId, BranchTaxRequest request, Guid actorUserId, CancellationToken cancellationToken = default);
}
