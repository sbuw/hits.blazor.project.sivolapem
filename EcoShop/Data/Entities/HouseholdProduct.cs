using EcoShop.Data.Enums;

namespace EcoShop.Data.Entities;

/// товар для дома
public sealed class HouseholdProduct : Product
{
    private HouseholdProduct() { }

    public HouseholdProduct(string name, string description, decimal price, int stock, Category category,
        EcoCertificate certificate, string material, bool biodegradable, bool reusable, string imageUrl = Placeholder)
        : base(name, description, price, stock, category, certificate, imageUrl)
    {
        if (string.IsNullOrWhiteSpace(material) || material.Length > 200) throw new DomainException("Некорректные характеристики товара.");
        Material = material.Trim();
        Biodegradable = biodegradable;
        Reusable = reusable;
    }

    public string Material { get; private set; } = "";
    public bool Biodegradable { get; private set; }
    public bool Reusable { get; private set; }

    public override string GetEcoDescription() => $"Материал: {Material}{(Biodegradable ? "; биоразлагаемый" : "")}";

    public override string GetStorageInfo() => Reusable ? "Многоразовый" : "Одноразовый";
}
