namespace EcoShop.Data.Entities;

/// отзыв о товаре
public sealed class Review
{
    public const int MinRating = 1;
    public const int MaxRating = 5;
    public const int MaxCommentLength = 1000;
    private Review() { }

    /// создает отзыв с оценкой от 1 до 5
    public Review(Guid productId, string userId, string authorName, int rating, string? comment)
    {
        if (productId == Guid.Empty || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(authorName) || authorName.Length > DeliveryRules.MaxNameLength)
            throw new DomainException("Укажите товар и автора отзыва.");
        if (rating is < MinRating or > MaxRating || comment?.Length > MaxCommentLength)
            throw new DomainException("Оценка должна быть от 1 до 5, комментарий — до 1000 символов.");
        ProductId = productId;
        UserId = userId;
        AuthorName = authorName;
        Rating = rating;
        Comment = comment?.Trim() ?? "";
    }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid ProductId { get; private set; }
    public string UserId { get; private set; } = "";
    public string AuthorName { get; private set; } = "";
    public int Rating { get; private set; }
    public string Comment { get; private set; } = "";
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
}
