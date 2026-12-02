using EcoShop.Data;
using EcoShop.Data.Entities;
using EcoShop.Data.Enums;
using EcoShop.Data.Services.Discounts;

namespace EcoShop.Tests;

public sealed class OrderCartDiscountTests
{
    [Fact]
    public void CartRejectsQuantityAboveStockAndCalculatesTotal()
    {
        var product = MakeProduct(125.50m, 3);
        var cart = new Cart();

        cart.Add(product, 2);
        Assert.Equal(251m, cart.Total);
        Assert.Throws<DomainException>(() => cart.Add(product, 2));
    }

    [Fact]
    public void OrderSnapshotsPriceAndSupportsStatusFlow()
    {
        var product = MakeProduct(100m, 2);
        var order = new Order("user-1");
        order.AddItem(product, 1);
        product.ChangePrice(200m);

        Assert.Equal(100m, Assert.Single(order.Items).UnitPrice);
        Assert.Equal(1, product.Stock);
        order.Confirm();
        order.Ship();
        order.Deliver();
        Assert.Equal(OrderStatus.Delivered, order.Status);
    }

    [Fact]
    public void CancellingOrderRestocksProducts()
    {
        var product = MakeProduct(100m, 2);
        var order = new Order("user-1");
        order.AddItem(product, 2);
        order.Confirm();

        order.Cancel(new Dictionary<Guid, Product> { [product.Id] = product });

        Assert.Equal(2, product.Stock);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Theory]
    [InlineData(5000, 500)]
    [InlineData(4999, 0)]
    public void CalculatesThresholdDiscount(decimal subtotal, decimal expected)
    {
        var order = MakeOrder(subtotal);
        Assert.Equal(expected, new PercentOverAmountDiscount().Calculate(order));
    }

    [Fact]
    public void CalculatesPromoCodeDiscountCaseInsensitively()
    {
        var order = MakeOrder(1000);
        Assert.Equal(100m, new PromoCodeDiscount(" eco10 ").Calculate(order));
        Assert.Equal(50m, new PromoCodeDiscount("GREEN5").Calculate(order));
        Assert.Equal(0m, new PromoCodeDiscount("unknown").Calculate(order));
    }

    [Fact]
    public void ValidatesDeliveryFieldsAndFee()
    {
        DeliveryRules.Validate("Анна Иванова", "+7 (999) 123-45-67", "ул. Лесная, 1");
        Assert.Equal(0m, DeliveryRules.CalculateFee(3000m));
        Assert.Equal(DeliveryRules.Fee, DeliveryRules.CalculateFee(2999.99m));
        Assert.Throws<DomainException>(() => DeliveryRules.Validate("", "123", "Адрес"));
    }

    private static Order MakeOrder(decimal subtotal)
    {
        var order = new Order("user-1");
        var product = MakeProduct(subtotal, 1);
        order.AddItem(product, 1);
        return order;
    }

    private static Product MakeProduct(decimal price, int stock) => new HouseholdProduct(
        "Щётка", "Для кухни", price, stock, new Category("Дом", "home"),
        EcoCertificate.FSC, "Дерево", true, true);
}
