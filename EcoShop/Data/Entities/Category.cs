namespace EcoShop.Data.Entities;

/// раздел каталога с одним уровнем вложенности
public sealed class Category
{
    private readonly List<Category> _children = [];
    private Category() { }

    public Category(string name, string slug, Category? parent = null)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 100 || string.IsNullOrWhiteSpace(slug) || slug.Length > 100 ||
            !System.Text.RegularExpressions.Regex.IsMatch(slug, "^[a-z0-9]+(-[a-z0-9]+)*$"))
            throw new DomainException("Некорректное название или адрес категории.");
        if (parent?.ParentId is not null) throw new DomainException("Допускается только один уровень подкатегорий.");
        Name = name.Trim();
        Slug = slug;
        Parent = parent;
        ParentId = parent?.Id;
        parent?._children.Add(this);
    }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = "";
    public string Slug { get; private set; } = "";
    public Guid? ParentId { get; private set; }
    public Category? Parent { get; private set; }
    public IReadOnlyCollection<Category> Children => _children.AsReadOnly();
}
