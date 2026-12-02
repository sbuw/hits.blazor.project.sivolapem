using EcoShop.Data.Entities;
using EcoShop.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EcoShop.Data.Services;

public sealed class CategoryService(IDbContextFactory<ApplicationDbContext> factory) : ICategoryService
{
    public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Categories.AsNoTracking().Include(category => category.Children).OrderBy(category => category.Name).ToListAsync(cancellationToken);
    }

    public async Task<Category?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.Categories.AsNoTracking().Include(category => category.Children).FirstOrDefaultAsync(category => category.Slug == slug, cancellationToken);
    }
}
