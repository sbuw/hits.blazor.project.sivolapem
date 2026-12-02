using EcoShop.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EcoShop.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<FoodProduct> FoodProducts => Set<FoodProduct>();
    public DbSet<CosmeticProduct> CosmeticProducts => Set<CosmeticProduct>();
    public DbSet<HouseholdProduct> HouseholdProducts => Set<HouseholdProduct>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(product => product.Id);
            entity.HasDiscriminator<string>("ProductType")
                .HasValue<FoodProduct>("Food")
                .HasValue<CosmeticProduct>("Cosmetic")
                .HasValue<HouseholdProduct>("Household");
            entity.Property(product => product.Name).HasMaxLength(100).IsRequired();
            entity.Property(product => product.Description).HasMaxLength(2000).IsRequired();
            entity.Property(product => product.Stock).IsConcurrencyToken();
            entity.Property(product => product.Price).HasPrecision(18, 2);
            entity.Property(product => product.ImageUrl).HasMaxLength(250).IsRequired();
            entity.Property(product => product.Certificate).HasConversion<string>().HasMaxLength(30);
            entity.Ignore(product => product.ReviewsCount);
            entity.Ignore(product => product.AverageRating);
            entity.HasOne(product => product.Category).WithMany().HasForeignKey(product => product.CategoryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(product => product.Reviews).WithOne().HasForeignKey(review => review.ProductId).OnDelete(DeleteBehavior.Cascade);
            entity.Metadata.FindNavigation(nameof(Product.Reviews))?.SetField("_reviews");
            entity.Metadata.FindNavigation(nameof(Product.Reviews))?.SetPropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<FoodProduct>().Property(product => product.ExpiryDate).HasConversion<string>().HasMaxLength(10);
        modelBuilder.Entity<CosmeticProduct>().Property(product => product.Ingredients).HasMaxLength(1000).IsRequired();
        modelBuilder.Entity<HouseholdProduct>().Property(product => product.Material).HasMaxLength(200).IsRequired();

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(category => category.Id);
            entity.Property(category => category.Name).HasMaxLength(100).IsRequired();
            entity.Property(category => category.Slug).HasMaxLength(100).IsRequired();
            entity.HasIndex(category => category.Slug).IsUnique();
            entity.HasOne(category => category.Parent).WithMany(category => category.Children).HasForeignKey(category => category.ParentId).OnDelete(DeleteBehavior.Restrict);
            entity.Metadata.FindNavigation(nameof(Category.Children))?.SetField("_children");
            entity.Metadata.FindNavigation(nameof(Category.Children))?.SetPropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(review => review.Id);
            entity.Property(review => review.UserId).HasMaxLength(450).IsRequired();
            entity.Property(review => review.AuthorName).HasMaxLength(200).IsRequired();
            entity.Property(review => review.Comment).HasMaxLength(1000).IsRequired();
            entity.HasIndex(review => new { review.ProductId, review.UserId }).IsUnique();
            entity.HasOne<ApplicationUser>().WithMany().HasForeignKey(review => review.UserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(order => order.Id);
            entity.Property(order => order.UserId).HasMaxLength(450).IsRequired();
            entity.Property(order => order.Status).IsConcurrencyToken().HasConversion<string>().HasMaxLength(20);
            entity.Property(order => order.Recipient).HasMaxLength(DeliveryRules.MaxNameLength);
            entity.Property(order => order.Phone).HasMaxLength(DeliveryRules.MaxPhoneLength);
            entity.Property(order => order.Address).HasMaxLength(DeliveryRules.MaxAddressLength);
            entity.Property(order => order.Email).HasMaxLength(256);
            entity.Property(order => order.Note).HasMaxLength(DeliveryRules.MaxNoteLength);
            entity.Property(order => order.Discount).HasPrecision(18, 2);
            entity.Ignore(order => order.Subtotal);
            entity.Ignore(order => order.Total);
            entity.Ignore(order => order.DeliveryFee);
            entity.Metadata.FindNavigation(nameof(Order.Items))?.SetField("_items");
            entity.Metadata.FindNavigation(nameof(Order.Items))?.SetPropertyAccessMode(PropertyAccessMode.Field);
            entity.HasOne<ApplicationUser>().WithMany().HasForeignKey(order => order.UserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(item => item.Id);
            entity.Property(item => item.ProductName).HasMaxLength(100).IsRequired();
            entity.Property(item => item.UnitPrice).HasPrecision(18, 2);
            entity.Ignore(item => item.LineTotal);
            entity.HasOne<Order>().WithMany(order => order.Items).HasForeignKey(item => item.OrderId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
