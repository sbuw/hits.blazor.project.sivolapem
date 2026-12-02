using EcoShop.Data.Entities;

namespace EcoShop.Data.Interfaces;

/// расчет скидки для заказа
public interface IDiscountStrategy
{
    /// возвращает размер скидки в рублях
    decimal Calculate(Order order);
}
