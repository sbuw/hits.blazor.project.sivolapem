using EcoShop.Data.Entities;
using EcoShop.Data.Enums;

namespace EcoShop.Data;

public sealed record ProductQuery(
    string? Search = null,
    Guid? CategoryId = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    EcoCertificate? Certificate = null,
    bool InStockOnly = false,
    double? MinimumRating = null,
    ProductSort Sort = ProductSort.Newest,
    int Page = 1,
    int PageSize = 12);

public enum ProductSort { PriceAscending, PriceDescending, Rating, Newest, Name }

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize)
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling((double)TotalCount / PageSize);
}

public sealed record ProductListItem(Guid Id, string Name, decimal Price, int Stock, string ImageUrl, string CategoryName, EcoCertificate Certificate, double AverageRating, int ReviewsCount);
public sealed record ProductDetails(Product Product);
public sealed record OrderSummary(Guid Id, OrderStatus Status, DateTime CreatedAt, decimal Subtotal, decimal Discount, decimal Total, int ItemsCount);
