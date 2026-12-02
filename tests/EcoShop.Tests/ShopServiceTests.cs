using EcoShop.Data;
using EcoShop.Data.Entities;
using EcoShop.Data.Enums;
using EcoShop.Data.Services;
using Microsoft.EntityFrameworkCore;

namespace EcoShop.Tests;

public class ShopServiceTests
{
    [Fact]
    public async Task CatalogIncludesSubcategoriesAndFiltersByRating()
    {
        var factory = new TestFactory();
        var (category, product) = await SeedAsync(factory);
        var reviews = new ReviewService(factory);
        await reviews.AddAsync(product.Id, "buyer", 5, null);
        await Assert.ThrowsAsync<DomainException>(() => reviews.AddAsync(product.Id, "buyer", 4, null));
        var catalog = new ProductService(factory);
        var result = await catalog.SearchAsync(new ProductQuery(CategoryId: category.Id, MinimumRating: 4, Sort: ProductSort.Rating));
        Assert.Equal(product.Id, Assert.Single(result.Items).Id);
        Assert.Equal(5, (await catalog.GetByIdAsync(product.Id))!.AverageRating);
    }

    [Fact]
    public async Task OrderChoosesBestDiscountAndCancellationRestocks()
    {
        var factory = new TestFactory();
        var (_, product) = await SeedAsync(factory);
        var orders = new OrderService(factory);
        var order = await orders.CreateAsync("buyer", new Dictionary<Guid, int> { [product.Id] = 2 }, "GREEN5");
        Assert.Equal(600m, order.Discount);
        Assert.Equal(5400m, order.Total);
        Assert.Null(await orders.GetByIdAsync(order.Id, "other"));
        var catalog = new ProductService(factory);
        Assert.Equal(1, (await catalog.GetByIdAsync(product.Id))!.Stock);
        await orders.CancelAsync(order.Id, "buyer");
        Assert.Equal(3, (await catalog.GetByIdAsync(product.Id))!.Stock);
    }

    private static async Task<(Category, Product)> SeedAsync(TestFactory factory)
    {
        await using var db = await factory.CreateDbContextAsync();
        var category = new Category("Дом", "home");
        var child = new Category("Кухня", "kitchen", category);
        var product = new HouseholdProduct("Щётка", "Для кухни", 3000m, 3, child, EcoCertificate.FSC, "Дерево", true, true);
        db.Products.Add(product);
        db.Users.Add(new ApplicationUser { Id = "buyer", UserName = "buyer" });
        await db.SaveChangesAsync();
        return (category, product);
    }

    private sealed class TestFactory : IDbContextFactory<ApplicationDbContext>
    {
        private readonly DbContextOptions<ApplicationDbContext> _options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;

        public ApplicationDbContext CreateDbContext() => new(_options);
        public Task<ApplicationDbContext> CreateDbContextAsync(CancellationToken cancellationToken = default) => Task.FromResult(CreateDbContext());
    }
}
