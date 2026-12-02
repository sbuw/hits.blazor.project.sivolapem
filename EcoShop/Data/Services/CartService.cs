using EcoShop.Data.Entities;
using EcoShop.Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.JSInterop;

namespace EcoShop.Data.Services;

public sealed class CartService(IDbContextFactory<ApplicationDbContext> factory, ProtectedSessionStorage storage) : ICartService
{
    private const string StorageKey = "ecoshop.cart.v1";
    private Task? _initialization;
    private readonly Cart _cart = new();
    public event EventHandler? OnChange;
    public IReadOnlyCollection<CartItem> Items => _cart.Items;
    public decimal Total => _cart.Total;

    public Task RestoreAsync() => _initialization ??= RestoreCoreAsync();

    private async Task RestoreCoreAsync()
    {
        Dictionary<Guid, int>? snapshot;
        try { snapshot = (await storage.GetAsync<Dictionary<Guid, int>>(StorageKey)).Value; }
        catch (System.Security.Cryptography.CryptographicException) { return; }
        catch (JSException) { return; }
        if (snapshot is null || snapshot.Count == 0) return;
        await using var db = await factory.CreateDbContextAsync();
        var ids = snapshot.Keys.ToArray();
        var products = await db.Products.AsNoTracking().Where(product => ids.Contains(product.Id)).ToListAsync();
        foreach (var product in products)
        {
            var quantity = Math.Min(product.Stock, snapshot[product.Id]);
            if (quantity > 0) _cart.Add(product, quantity);
        }
        OnChange?.Invoke(this, EventArgs.Empty);
    }

    private async Task SaveAsync()
    {
        OnChange?.Invoke(this, EventArgs.Empty);
        try { await storage.SetAsync(StorageKey, Items.ToDictionary(item => item.ProductId, item => item.Quantity)); }
        catch (JSException) { }
    }

    public async Task AddAsync(Guid productId, int quantity = 1, CancellationToken cancellationToken = default)
    {
        await RestoreAsync();
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(candidate => candidate.Id == productId, cancellationToken) ?? throw new DomainException("Товар не найден.");
        _cart.Add(product, quantity);
        await SaveAsync();
    }
    public async Task RemoveAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        await RestoreAsync();
        cancellationToken.ThrowIfCancellationRequested();
        _cart.Remove(productId);
        await SaveAsync();
    }
    public async Task SetQuantityAsync(Guid productId, int quantity, CancellationToken cancellationToken = default)
    {
        await RestoreAsync();
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(candidate => candidate.Id == productId, cancellationToken) ?? throw new DomainException("Товар не найден.");
        _cart.SetQuantity(product, quantity);
        await SaveAsync();
    }
    public async Task ClearAsync(CancellationToken cancellationToken = default)
    {
        await RestoreAsync();
        cancellationToken.ThrowIfCancellationRequested();
        _cart.Clear();
        await SaveAsync();
    }
}
