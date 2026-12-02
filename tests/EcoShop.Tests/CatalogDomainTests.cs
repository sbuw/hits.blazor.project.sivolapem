using EcoShop.Data;
using EcoShop.Data.Entities;
using EcoShop.Data.Enums;

namespace EcoShop.Tests;

public class CatalogDomainTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void RejectsNonPositivePrice(int price) => Assert.Throws<DomainException>(() => MakeProduct(price));

    [Fact]
    public void CalculatesRatingAndRejectsDuplicates()
    {
        var product = MakeProduct();
        Assert.Equal(0, product.AverageRating);
        product.AddReview(new Review(product.Id, "first", "Анна", 4, null));
        product.AddReview(new Review(product.Id, "second", "Иван", 5, "Отлично"));
        product.AddReview(new Review(product.Id, "third", "Павел", 5, null));
        Assert.Throws<DomainException>(() => product.AddReview(new Review(product.Id, "first", "Анна", 1, null)));
        Assert.Equal(4.7, product.AverageRating);
        Assert.Equal(3, product.ReviewsCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void RejectsInvalidRating(int rating) => Assert.Throws<DomainException>(() =>
        new Review(Guid.NewGuid(), "user", "Анна", rating, null));

    [Fact]
    public void DoesNotPermitGrandchildren()
    {
        var root = new Category("Дом", "home");
        var child = new Category("Кухня", "kitchen", root);
        Assert.Same(child, Assert.Single(root.Children));
        Assert.Throws<DomainException>(() => new Category("Посуда", "dishes", child));
    }

    [Fact]
    public void UsesProductSubtypeDescriptions()
    {
        var category = new Category("Разное", "misc");
        Product food = new FoodProduct("Овёс", "Зерно", 100, 2, category, EcoCertificate.EuOrganic, new DateOnly(2030, 1, 1), true, 500);
        Product cosmetic = new CosmeticProduct("Мыло", "Для рук", 100, 2, category, EcoCertificate.Ecocert, "Масло", 150, true);
        Assert.Contains("веганский", food.GetEcoDescription());
        Assert.Contains("01.01.2030", food.GetStorageInfo());
        Assert.Contains("Масло", cosmetic.GetEcoDescription());
        Assert.Contains("150", cosmetic.GetStorageInfo());
        Assert.Equal("Многоразовый", MakeProduct().GetStorageInfo());
    }

    private static Product MakeProduct(decimal price = 100) => new HouseholdProduct("Щётка", "Для кухни", price, 3,
        new Category("Дом", "home"), EcoCertificate.FSC, "Дерево", true, true);
}
