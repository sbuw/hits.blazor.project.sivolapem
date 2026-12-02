using EcoShop.Data.Entities;
using EcoShop.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcoShop.Data.Services;

public sealed class ProductService(IDbContextFactory<ApplicationDbContext> factory) : IProductService
{
    public async Task<PagedResult<ProductListItem>> SearchAsync(ProductQuery query, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var products = db.Products.AsNoTracking().Include(product => product.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(query.Search)) products = products.Where(product => product.Name.Contains(query.Search.Trim()));
        if (query.CategoryId is Guid categoryId) products = products.Where(product => product.CategoryId == categoryId || product.Category.ParentId == categoryId);
        if (query.MinPrice is decimal min) products = products.Where(product => product.Price >= min);
        if (query.MaxPrice is decimal max) products = products.Where(product => product.Price <= max);
        if (query.Certificate is EcoShop.Data.Enums.EcoCertificate certificate) products = products.Where(product => product.Certificate == certificate);
        if (query.InStockOnly) products = products.Where(product => product.Stock > 0);
        var projected = products.Select(p => new
        {
            p.Id, p.Name, p.Price, p.Stock, p.ImageUrl, CategoryName = p.Category.Name, p.Certificate, p.CreatedAt,
            AverageRating = p.Reviews.Select(r => (double?)r.Rating).Average() ?? 0,
            ReviewsCount = p.Reviews.Count
        });
        if (query.MinimumRating is double rating) projected = projected.Where(p => p.AverageRating >= rating);
        var ordered = query.Sort switch
        {
            ProductSort.PriceAscending => projected.OrderBy(p => p.Price),
            ProductSort.PriceDescending => projected.OrderByDescending(p => p.Price),
            ProductSort.Rating => projected.OrderByDescending(p => p.AverageRating),
            ProductSort.Name => projected.OrderBy(p => p.Name),
            _ => projected.OrderByDescending(p => p.CreatedAt)
        };
        var pageSize = Math.Clamp(query.PageSize, 1, 100);
        var total = await projected.CountAsync(cancellationToken);
        var lastPage = Math.Max(1, (int)Math.Ceiling((double)total / pageSize));
        var page = Math.Clamp(query.Page, 1, lastPage);
        var items = await ordered.ThenBy(p => p.Id).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(p => new ProductListItem(p.Id, p.Name, p.Price, p.Stock, p.ImageUrl, p.CategoryName, p.Certificate,
                Math.Round(p.AverageRating, 1), p.ReviewsCount)).ToListAsync(cancellationToken);
        return new PagedResult<ProductListItem>(items, total, page, pageSize);
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Products.AsNoTracking().Include(product => product.Category).Include(product => product.Reviews).FirstOrDefaultAsync(product => product.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Products.AsNoTracking().AnyAsync(product => product.Id == id, cancellationToken);
    }

    public async Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        db.Products.Update(product);
        await db.SaveChangesAsync(cancellationToken);
    }
}
