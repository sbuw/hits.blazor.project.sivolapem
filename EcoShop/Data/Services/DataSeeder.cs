using EcoShop.Data.Entities;
using EcoShop.Data.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EcoShop.Data.Services;

public sealed class DataSeeder(IDbContextFactory<ApplicationDbContext> factory, UserManager<ApplicationUser> users, IWebHostEnvironment environment)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        if (!await db.Categories.AsNoTracking().AnyAsync(cancellationToken))
            await SeedCatalogAsync(db, cancellationToken);

        if (!environment.IsDevelopment()) return;

        const int demoUserCount = 3;
        const string demoPassword = "Demo123!";
        var products = await db.Products.AsNoTracking().OrderBy(p => p.Name).Select(p => p.Id).ToListAsync(cancellationToken);
        for (var index = 1; index <= demoUserCount; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var email = $"demo{index}@eco.local";
            var user = await users.FindByEmailAsync(email);
            if (user is null)
            {
                user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true };
                user.SetDeliveryProfile($"Демо-покупатель {index}", "+7 999 123-45-67", "ул. Лесная, 1");
                var result = await users.CreateAsync(user, demoPassword);
                if (!result.Succeeded)
                    throw new InvalidOperationException($"Не удалось создать демонстрационный аккаунт: {string.Join(", ", result.Errors.Select(e => e.Code))}");
            }
            if (string.IsNullOrWhiteSpace(user.FullName)) continue;
            var reviewed = await db.Reviews.AsNoTracking().Where(r => r.UserId == user.Id).Select(r => r.ProductId).ToListAsync(cancellationToken);
            var reviewedIds = reviewed.ToHashSet();
            foreach (var productId in products.Skip(index - 1).Where((_, position) => position % index == 0))
                if (!reviewedIds.Contains(productId))
                    db.Reviews.Add(new Review(productId, user.Id, user.FullName, Review.MaxRating - index + 1, "Товаром доволен."));
        }
        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedCatalogAsync(ApplicationDbContext db, CancellationToken cancellationToken)
    {
        var food = new Category("Еда", "food");
        var cosmetics = new Category("Косметика", "cosmetics");
        var household = new Category("Для дома", "household");
        var gifts = new Category("Подарки", "gifts");
        var snacks = new Category("Полезные перекусы", "healthy-snacks", food);
        var care = new Category("Уход за лицом", "face-care", cosmetics);
        db.Categories.AddRange(food, cosmetics, household, gifts, snacks, care);
        await db.SaveChangesAsync(cancellationToken);

        for (var index = 1; index <= 6; index++)
        {
            db.Products.Add(new FoodProduct($"Органический продукт {index}", "Экологичный продукт от проверенного производителя.", 150m + index * 25, 20 + index, index % 2 == 0 ? snacks : food, EcoCertificate.Vegan, DateOnly.FromDateTime(DateTime.UtcNow.AddMonths(index)), index % 2 == 0, 100 + index * 50));
            db.Products.Add(new CosmeticProduct($"Натуральная косметика {index}", "Натуральный уход без лишней упаковки.", 350m + index * 40, 15 + index, index % 2 == 0 ? care : cosmetics, EcoCertificate.Ecocert, "Масла и растительные экстракты", 50 + index * 10, true));
            db.Products.Add(new HouseholdProduct($"Эко-товар для дома {index}", "Практичная многоразовая вещь для дома.", 500m + index * 60, 10 + index, household, EcoCertificate.FSC, "Переработанное сырьё", true, true));
        }
        await db.SaveChangesAsync(cancellationToken);
    }
}
