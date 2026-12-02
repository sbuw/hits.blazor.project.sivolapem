using EcoShop.Data.Enums;

namespace EcoShop.Data.Entities;

/// косметика
public sealed class CosmeticProduct : Product
{
    private CosmeticProduct() { }

    public CosmeticProduct(string name, string description, decimal price, int stock, Category category,
        EcoCertificate certificate, string ingredients, int volumeMl, bool crueltyFree, string imageUrl = Placeholder)
        : base(name, description, price, stock, category, certificate, imageUrl)
    {
        if (string.IsNullOrWhiteSpace(ingredients) || ingredients.Length > 1000 || volumeMl <= 0) throw new DomainException("Некорректные характеристики товара.");
        Ingredients = ingredients.Trim();
        VolumeMl = volumeMl;
        CrueltyFree = crueltyFree;
    }

    public string Ingredients { get; private set; } = "";
    public int VolumeMl { get; private set; }
    public bool CrueltyFree { get; private set; }

    public override string GetEcoDescription() => $"Состав: {Ingredients}{(CrueltyFree ? "; не тестируется на животных" : "")}";

    public override string GetStorageInfo() => $"Объём {VolumeMl} мл";
}
