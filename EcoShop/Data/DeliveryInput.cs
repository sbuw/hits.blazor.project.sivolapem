namespace EcoShop.Data;

/// контактные данные и комментарий для доставки
public sealed record DeliveryInput(string Name, string Phone, string Address, string? Note);
