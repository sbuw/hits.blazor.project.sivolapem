using EcoShop.Data.Enums;

namespace EcoShop.Data.Entities;

/// товар с остатком, ценой и отзывами
public abstract class Product
{
    public const string Placeholder = "/img/product.svg";
    private readonly List<Review> _reviews = [];
    private protected Product() { }

    /// проверяет общие характеристики товара
    protected Product(string name, string description, decimal price, int stock, Category category, EcoCertificate certificate, string imageUrl)
    {
        if (name?.Trim().Length is not (>= 2 and <= 100) || string.IsNullOrWhiteSpace(description) || description.Length > 2000)
            throw new DomainException("Проверьте название и описание товара.");
        if (stock < 0 || category is null || !Enum.IsDefined(certificate))
            throw new DomainException("Некорректный остаток, категория или сертификат.");
        if (imageUrl is null || imageUrl.Length > 250 || !System.Text.RegularExpressions.Regex.IsMatch(imageUrl, @"^/img/[a-zA-Z0-9_-]+\.[a-zA-Z0-9]+$"))
            throw new DomainException("Изображение должно находиться в папке /img/.");
        Name = name.Trim();
        Description = description.Trim();
        ChangePrice(price);
        Stock = stock;
        Category = category;
        CategoryId = category.Id;
        Certificate = certificate;
        ImageUrl = imageUrl;
    }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = "";
    public string Description { get; private set; } = "";
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public Guid CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;
    public string ImageUrl { get; private set; } = Placeholder;
    public EcoCertificate Certificate { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public IReadOnlyCollection<Review> Reviews => _reviews.AsReadOnly();
    public int ReviewsCount => _reviews.Count;
    public double AverageRating => ReviewsCount == 0 ? 0 : Math.Round(_reviews.Average(r => r.Rating), 1, MidpointRounding.AwayFromZero);

    /// добавляет единственный отзыв покупателя
    public void AddReview(Review review)
    {
        if (review is null || review.ProductId != Id) throw new DomainException("Отзыв относится к другому товару.");
        if (_reviews.Any(r => r.UserId == review.UserId)) throw new DomainException("Вы уже оставили отзыв на этот товар.");
        _reviews.Add(review);
    }

    /// устанавливает цену
    public void ChangePrice(decimal price)
    {
        var rounded = Math.Round(price, 2);
        if (rounded <= 0 || rounded > 999_999_999.99m) throw new DomainException("Укажите допустимую положительную цену.");
        Price = rounded;
    }

    /// минус колво со склада
    public void Reserve(int quantity)
    {
        if (quantity <= 0 || quantity > Stock) throw new DomainException($"Недостаточно товара «{Name}». В наличии: {Stock}.");
        Stock -= quantity;
    }

    /// возвращает колво на склад
    public void Restock(int quantity)
    {
        if (quantity <= 0 || quantity > int.MaxValue - Stock) throw new DomainException("Недопустимое количество для возврата.");
        Stock += quantity;
    }

    /// описывает эко св-ва
    public abstract string GetEcoDescription();

    /// описывает хранение
    public abstract string GetStorageInfo();
}
