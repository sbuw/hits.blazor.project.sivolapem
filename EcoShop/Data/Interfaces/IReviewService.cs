using EcoShop.Data.Entities;

namespace EcoShop.Data.Interfaces;

public interface IReviewService
{
    Task<IReadOnlyList<Review>> GetForProductAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<Review> AddAsync(Guid productId, string userId, int rating, string? comment, CancellationToken cancellationToken = default);
}
