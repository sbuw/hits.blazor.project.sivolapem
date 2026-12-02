namespace EcoShop.Data.Entities;

/// корзина
public sealed class Cart
{
    private readonly List<CartItem> _items = [];

    public IReadOnlyCollection<CartItem> Items => _items.AsReadOnly();
    public decimal Total => Math.Round(_items.Sum(item => item.LineTotal), 2);

    /// добавляет товар или увеличивает колво
    public void Add(Product product, int quantity = 1)
    {
        if (product is null || quantity <= 0)
            throw new DomainException("Некорректная позиция корзины.");

        var existing = _items.FirstOrDefault(item => item.ProductId == product.Id);
        var resultingQuantity = (existing?.Quantity ?? 0) + quantity;
        if (resultingQuantity > product.Stock)
            throw new DomainException("Количество товара превышает остаток.");

        if (existing is null)
            _items.Add(new CartItem(product, quantity));
        else
            existing.SetQuantity(resultingQuantity, product.Stock);
    }

    /// удаляет позицию по ID
    public void Remove(Guid productId) => _items.RemoveAll(item => item.ProductId == productId);

    /// устанавливает количество позиции с проверкой остатка
    public void SetQuantity(Product product, int quantity)
    {
        if (product is null)
            throw new DomainException("Товар отсутствует в корзине.");

        var item = _items.FirstOrDefault(candidate => candidate.ProductId == product.Id);
        if (item is null)
            throw new DomainException("Товар отсутствует в корзине.");
        item.SetQuantity(quantity, product.Stock);
    }

    /// очищает корзину
    public void Clear() => _items.Clear();
}
