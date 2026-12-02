using EcoShop.Data.Entities;
using EcoShop.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcoShop.Data.Services;

public sealed class ReviewService(IDbContextFactory<ApplicationDbContext> factory) : IReviewService
{
    public async Task<IReadOnlyList<Review>> GetForProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Reviews.AsNoTracking().Where(review => review.ProductId == productId).OrderByDescending(review => review.CreatedAt).ToListAsync(cancellationToken);
    }

    public async Task<Review> AddAsync(Guid productId, string userId, int rating, string? comment, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        if (!await db.Products.AsNoTracking().AnyAsync(product => product.Id == productId, cancellationToken)) throw new DomainException("Товар не найден.");
        if (await db.Reviews.AsNoTracking().AnyAsync(review => review.ProductId == productId && review.UserId == userId, cancellationToken)) throw new DomainException("Вы уже оставили отзыв на этот товар.");
        var name = await db.Users.AsNoTracking().Where(u => u.Id == userId).Select(u => u.FullName).FirstOrDefaultAsync(cancellationToken)
            ?? throw new DomainException("Покупатель не найден.");
        var authorName = string.IsNullOrWhiteSpace(name) ? "Покупатель" : name;
        var review = new Review(productId, userId, authorName, rating, comment);
        db.Reviews.Add(review);
        try { await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
        {
            throw new DomainException("Вы уже оставили отзыв на этот товар.");
        }
        return review;
    }
}
