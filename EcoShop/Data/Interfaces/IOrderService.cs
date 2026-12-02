using EcoShop.Data.Entities;

namespace EcoShop.Data.Interfaces;

public interface IOrderService
{
    Task<Order> QuoteAsync(string userId, IReadOnlyDictionary<Guid, int> items, string? promoCode, CancellationToken cancellationToken = default);
    Task<DeliveryInput?> GetProfileAsync(string userId, CancellationToken cancellationToken = default);
    Task<Order> CreateAsync(string userId, IReadOnlyDictionary<Guid, int> items, string? promoCode = null, DeliveryInput? delivery = null, CancellationToken cancellationToken = default);
    Task<Order?> GetByIdAsync(Guid id, string userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<OrderSummary>> GetForUserAsync(string userId, CancellationToken cancellationToken = default);
    Task CancelAsync(Guid id, string userId, CancellationToken cancellationToken = default);
}
