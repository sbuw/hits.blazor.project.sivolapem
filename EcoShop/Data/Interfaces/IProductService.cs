using EcoShop.Data.Entities;

namespace EcoShop.Data.Interfaces;

public interface IProductService
{
    Task<PagedResult<ProductListItem>> SearchAsync(ProductQuery query, CancellationToken cancellationToken = default);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateAsync(Product product, CancellationToken cancellationToken = default);
}
