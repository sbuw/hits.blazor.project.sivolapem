using EcoShop.Data.Enums;

namespace EcoShop.Data.Entities;

/// прродукт - еда
public sealed class FoodProduct : Product
{
    private FoodProduct() { }

    public FoodProduct(string name, string description, decimal price, int stock, Category category,
        EcoCertificate certificate, DateOnly expiryDate, bool isVegan, int weightGrams, string imageUrl = Placeholder)
        : base(name, description, price, stock, category, certificate, imageUrl)
    {
        if (expiryDate == default || weightGrams <= 0) throw new DomainException("Некорректные характеристики товара.");
        ExpiryDate = expiryDate;
        IsVegan = isVegan;
        WeightGrams = weightGrams;
    }

    public DateOnly ExpiryDate { get; private set; }
    public bool IsVegan { get; private set; }
    public int WeightGrams { get; private set; }

    public override string GetEcoDescription() => $"Органический продукт{(IsVegan ? ", веганский" : "")}, вес {WeightGrams} г";

    public override string GetStorageInfo() => $"Годен до {ExpiryDate:dd.MM.yyyy}";
}
