using EcoShop.Data.Enums;

namespace EcoShop.Data.Entities;

/// заказ пользователя
public sealed class Order
{
    private readonly List<OrderItem> _items = [];
    private readonly Dictionary<Guid, Product> _reservedProducts = [];
    private Order() { }

    public Order(string userId)
    {
        if (string.IsNullOrWhiteSpace(userId))
            throw new DomainException("Заказ должен принадлежать пользователю.");

        UserId = userId.Trim();
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public string UserId { get; private set; } = string.Empty;
    public OrderStatus Status { get; private set; } = OrderStatus.New;
    public DateTime CreatedAt { get; private set; }
    public decimal Subtotal => Math.Round(_items.Sum(item => item.LineTotal), 2);
    public string Recipient { get; private set; } = "";
    public string Phone { get; private set; } = "";
    public string Address { get; private set; } = "";
    public string Email { get; private set; } = "";
    public string Note { get; private set; } = "";

    /// фиксирует контактные данные получателя в заказе
    public void SetDelivery(string recipient, string phone, string address, string email, string? note)
    {
        if (Status != OrderStatus.New) throw new DomainException("Нельзя изменить доставку оформленного заказа.");
        DeliveryRules.Validate(recipient, phone, address);
        if (string.IsNullOrWhiteSpace(email) || !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email))
            throw new DomainException("Укажите корректный email в профиле.");
        if (note?.Length > DeliveryRules.MaxNoteLength) throw new DomainException("Слишком длинный комментарий.");
        Recipient = recipient.Trim();
        Phone = phone.Trim();
        Address = address.Trim();
        Email = email;
        Note = note?.Trim() ?? "";
    }

    public decimal Discount { get; private set; }
    public decimal Total => Math.Round(Subtotal - Discount + DeliveryRules.CalculateFee(Subtotal), 2);
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public decimal DeliveryFee => DeliveryRules.CalculateFee(Subtotal);

    /// добавляет товар и резервирует его на складе
    public void AddItem(Product product, int quantity)
    {
        if (Status != OrderStatus.New)
            throw new DomainException("Нельзя изменять подтверждённый заказ.");
        if (product is null || quantity <= 0)
            throw new DomainException("Некорректная позиция заказа.");

        var existing = _items.FirstOrDefault(item => item.ProductId == product.Id);
        if (existing is not null)
            throw new DomainException("Товар уже добавлен в заказ.");

        product.Reserve(quantity);
        _items.Add(new OrderItem(Id, product, quantity));
        _reservedProducts.Add(product.Id, product);
    }

    /// устанавливает скидку, не превышающую подытог
    public void ApplyDiscount(decimal discount)
    {
        if (discount < 0m || discount > Subtotal)
            throw new DomainException("Некорректная сумма скидки.");
        Discount = Math.Round(discount, 2);
    }

    /// подтверждает заказ с хотя бы одной позицией
    public void Confirm()
    {
        if (Status != OrderStatus.New || _items.Count == 0)
            throw new DomainException("Заказ нельзя подтвердить.");
        Status = OrderStatus.Confirmed;
    }

    /// передаёт подтверждённый заказ в доставку
    public void Ship()
    {
        if (Status != OrderStatus.Confirmed)
            throw new DomainException("Отправить можно только подтверждённый заказ.");
        Status = OrderStatus.Shipped;
    }

    /// отмечает отправленный заказ доставленным
    public void Deliver()
    {
        if (Status != OrderStatus.Shipped)
            throw new DomainException("Доставить можно только отправленный заказ.");
        Status = OrderStatus.Delivered;
    }

    /// отменяет заказ и возвращает остатки
    public void Cancel() => Cancel(_reservedProducts);

    /// отменяет заказ и возвращает остатки через переданный каталог товаров
    public void Cancel(IReadOnlyDictionary<Guid, Product> products)
    {
        if (Status is not (OrderStatus.New or OrderStatus.Confirmed))
            throw new DomainException("Этот заказ нельзя отменить.");

        foreach (var item in _items)
            if (!products.TryGetValue(item.ProductId, out var product))
                throw new DomainException("Не найден товар для возврата на склад.");
            else
                product.Restock(item.Quantity);

        Status = OrderStatus.Cancelled;
    }
}
