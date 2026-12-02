using EcoShop.Data;
using EcoShop.Data.Entities;
using EcoShop.Data.Enums;
using EcoShop.Data.Services.Discounts;

namespace EcoShop.Tests;

public class OrderDomainTests
{
    [Fact]
    public void OrderReservesStockAndCancelRestoresIt()
    {
        var product = MakeProduct(10, 100);
        var order = new Order("user-1");
        order.AddItem(product, 3);
        Assert.Equal(97, product.Stock);
        order.Confirm();
        order.Cancel(new Dictionary<Guid, Product> { [product.Id] = product });
        Assert.Equal(100, product.Stock);
        Assert.Equal(OrderStatus.Cancelled, order.Status);
    }

    [Fact]
    public void OrderFollowsStatusTransitions()
    {
        var product = MakeProduct(10, 100);
        var order = new Order("user-1");
        Assert.Throws<DomainException>(order.Confirm);
        order.AddItem(product, 1);
        order.Confirm();
        order.Ship();
        order.Deliver();
        Assert.Throws<DomainException>(() => order.Cancel(new Dictionary<Guid, Product> { [product.Id] = product }));
    }

    [Fact]
    public void DiscountStrategiesCalculateExpectedBestValues()
    {
        var product = MakeProduct(6000, 3);
        var order = new Order("user-1");
        order.AddItem(product, 1);
        Assert.Equal(600m, new PercentOverAmountDiscount().Calculate(order));
        Assert.Equal(600m, new PromoCodeDiscount("eco10").Calculate(order));
        Assert.Equal(300m, new PromoCodeDiscount("GREEN5").Calculate(order));
        Assert.Equal(0m, new NoDiscount().Calculate(order));
    }

    [Theory]
    [InlineData(2999, 300)]
    [InlineData(3000, 0)]
    public void DeliveryUsesFreeThreshold(decimal subtotal, decimal expected)
        => Assert.Equal(expected, DeliveryRules.CalculateFee(subtotal));

    private static Product MakeProduct(decimal price, int stock) => new HouseholdProduct(
        "Щётка", "Для кухни", price, stock, new Category("Дом", Guid.NewGuid().ToString("N")),
        EcoCertificate.FSC, "Дерево", true, true);
}
