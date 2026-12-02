using EcoShop.Data.Entities;
using EcoShop.Data.Interfaces;

namespace EcoShop.Data.Services.Discounts;

/// скидка 10 процентов при достижении порога заказа
public sealed class PercentOverAmountDiscount : IDiscountStrategy
{
    private const decimal Threshold = 5000m;
    private const decimal Percent = 0.10m;

    public decimal Calculate(Order order) => order.Subtotal >= Threshold
        ? Math.Round(order.Subtotal * Percent, 2)
        : 0m;
}
