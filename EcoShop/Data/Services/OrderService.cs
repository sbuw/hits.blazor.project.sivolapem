using EcoShop.Data.Entities;
using EcoShop.Data.Interfaces;
using EcoShop.Data.Services.Discounts;
using Microsoft.EntityFrameworkCore;

namespace EcoShop.Data.Services;

public sealed class OrderService(IDbContextFactory<ApplicationDbContext> factory) : IOrderService
{
    public async Task<DeliveryInput?> GetProfileAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Users.AsNoTracking().Where(user => user.Id == userId)
            .Select(user => new DeliveryInput(user.FullName, user.Phone, user.Address, null)).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Order> CreateAsync(string userId, IReadOnlyDictionary<Guid, int> items, string? promoCode = null, DeliveryInput? delivery = null, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var ids = items.Keys.ToArray();
        var products = await db.Products.Where(product => ids.Contains(product.Id)).ToDictionaryAsync(product => product.Id, cancellationToken);
        var order = new Order(userId);
        if (delivery is not null)
        {
            var user = await db.Users.FirstOrDefaultAsync(user => user.Id == userId, cancellationToken)
                ?? throw new DomainException("Покупатель не найден.");
            order.SetDelivery(delivery.Name, delivery.Phone, delivery.Address, user.Email ?? "", delivery.Note);
            user.SetDeliveryProfile(delivery.Name, delivery.Phone, delivery.Address);
        }
        Populate(order, items, products, promoCode);
        order.Confirm();
        db.Orders.Add(order);
        try { await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateConcurrencyException) { throw new DomainException("Данные изменились. Повторите операцию."); }
        return order;
    }

    public async Task<Order> QuoteAsync(string userId, IReadOnlyDictionary<Guid, int> items, string? promoCode, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var ids = items.Keys.ToArray();
        var products = await db.Products.AsNoTracking().Where(product => ids.Contains(product.Id)).ToDictionaryAsync(product => product.Id, cancellationToken);
        var order = new Order(userId);
        Populate(order, items, products, promoCode);
        return order;
    }

    private static void Populate(Order order, IReadOnlyDictionary<Guid, int> items, IReadOnlyDictionary<Guid, Product> products, string? promoCode)
    {
        foreach (var item in items)
        {
            if (!products.TryGetValue(item.Key, out var product)) throw new DomainException("Один из товаров не найден.");
            order.AddItem(product, item.Value);
        }
        IDiscountStrategy[] strategies = [new NoDiscount(), new PercentOverAmountDiscount(), new PromoCodeDiscount(promoCode)];
        order.ApplyDiscount(strategies.Max(strategy => strategy.Calculate(order)));
    }

    public async Task<Order?> GetByIdAsync(Guid id, string userId, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Orders.AsNoTracking().Include(order => order.Items).FirstOrDefaultAsync(order => order.Id == id && order.UserId == userId, cancellationToken);
    }

    public async Task<IReadOnlyList<OrderSummary>> GetForUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Orders.AsNoTracking().Where(order => order.UserId == userId).OrderByDescending(order => order.CreatedAt).Select(order => new OrderSummary(order.Id, order.Status, order.CreatedAt, order.Items.Sum(item => item.UnitPrice * item.Quantity), order.Discount, order.Items.Sum(item => item.UnitPrice * item.Quantity) - order.Discount + (order.Items.Sum(item => item.UnitPrice * item.Quantity) >= DeliveryRules.FreeThreshold ? 0m : DeliveryRules.Fee), order.Items.Count)).ToListAsync(cancellationToken);
    }

    public async Task CancelAsync(Guid id, string userId, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var order = await db.Orders.Include(candidate => candidate.Items).FirstOrDefaultAsync(candidate => candidate.Id == id && candidate.UserId == userId, cancellationToken) ?? throw new DomainException("Заказ не найден.");
        var productIds = order.Items.Select(item => item.ProductId).ToArray();
        var products = await db.Products.Where(product => productIds.Contains(product.Id)).ToDictionaryAsync(product => product.Id, cancellationToken);
        order.Cancel(products);
        try { await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateConcurrencyException) { throw new DomainException("Данные изменились. Повторите операцию."); }
    }
}
