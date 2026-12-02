using EcoShop.Data.Entities;
using EcoShop.Data.Interfaces;

namespace EcoShop.Data.Services.Discounts;

public sealed class NoDiscount : IDiscountStrategy
{
    public decimal Calculate(Order order) => 0m;
}
