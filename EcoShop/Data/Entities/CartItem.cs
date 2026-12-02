namespace EcoShop.Data.Entities;

/// позиция корзины
public sealed class CartItem
{
    internal CartItem(Product product, int quantity)
    {
        if (product is null || quantity <= 0 || quantity > product.Stock)
            throw new DomainException("Количество товара превышает остаток.");

        ProductId = product.Id;
        ProductName = product.Name;
        UnitPrice = product.Price;
        Quantity = quantity;
    }

    public Guid ProductId { get; }
    public string ProductName { get; }
    public decimal UnitPrice { get; }
    public int Quantity { get; private set; }
    public decimal LineTotal => Math.Round(UnitPrice * Quantity, 2);

    internal void SetQuantity(int quantity, int stock)
    {
        if (quantity <= 0 || quantity > stock)
            throw new DomainException("Количество товара превышает остаток.");
        Quantity = quantity;
    }
}
