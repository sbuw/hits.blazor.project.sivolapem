using EcoShop.Data.Entities;
using EcoShop.Data.Interfaces;

namespace EcoShop.Data.Services.Discounts;

/// скидка по промокоду
public sealed class PromoCodeDiscount(string? promoCode) : IDiscountStrategy
{
    private const decimal EcoPercent = 0.10m;
    private const decimal GreenPercent = 0.05m;

    /// промокод нормализуется без учёта регистра
    public string PromoCode { get; } = promoCode?.Trim().ToUpperInvariant() ?? string.Empty;

    public decimal Calculate(Order order) => PromoCode switch
    {
        "ECO10" => Math.Round(order.Subtotal * EcoPercent, 2),
        "GREEN5" => Math.Round(order.Subtotal * GreenPercent, 2),
        _ => 0m
    };
}
