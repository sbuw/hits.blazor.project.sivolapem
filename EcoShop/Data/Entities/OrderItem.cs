namespace EcoShop.Data.Entities;

/// позиция заказа с названием и ценой
public sealed class OrderItem
{
    private OrderItem() { }

    internal OrderItem(Guid orderId, Product product, int quantity)
    {
        if (quantity <= 0)
            throw new DomainException("Количество товара должно быть положительным.");

        OrderId = orderId;
        ProductId = product.Id;
        ProductName = product.Name;
        UnitPrice = product.Price;
        Quantity = quantity;
    }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal LineTotal => Math.Round(UnitPrice * Quantity, 2);
}
