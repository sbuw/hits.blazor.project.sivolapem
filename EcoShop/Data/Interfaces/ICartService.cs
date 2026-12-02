using EcoShop.Data.Entities;

namespace EcoShop.Data.Interfaces;

public interface ICartService
{
    event EventHandler? OnChange;
    IReadOnlyCollection<CartItem> Items { get; }
    decimal Total { get; }
    Task RestoreAsync();
    Task AddAsync(Guid productId, int quantity = 1, CancellationToken cancellationToken = default);
    Task RemoveAsync(Guid productId, CancellationToken cancellationToken = default);
    Task SetQuantityAsync(Guid productId, int quantity, CancellationToken cancellationToken = default);
    Task ClearAsync(CancellationToken cancellationToken = default);
}
