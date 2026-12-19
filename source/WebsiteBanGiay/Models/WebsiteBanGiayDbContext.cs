using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WebsiteBanGiay.Models.Entities;

namespace WebsiteBanGiay.Models;

public class WebsiteBanGiayDbContext(DbContextOptions<WebsiteBanGiayDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductSize> ProductSizes => Set<ProductSize>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    public IQueryable<Product> VisibleProducts => Products.Where(p => p.IsActive && p.Category.IsActive);

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.HasIndex(u => u.ResetToken).IsUnique();
            e.Property(u => u.Phone).IsUnicode(false);
            e.ToTable(t => t.HasCheckConstraint("ck_users_role", "[role] IN ('Admin','Customer')"));
        });
        model.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
        model.Entity<Product>(e =>
        {
            e.HasOne(p => p.Category).WithMany().OnDelete(DeleteBehavior.Restrict);
            e.Property(p => p.Price).HasPrecision(18, 0);
            e.Property(p => p.SalePrice).HasPrecision(18, 0);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_products_price", "[price] > 0");
                t.HasCheckConstraint("ck_products_sale_price", "[sale_price] IS NULL OR ([sale_price] > 0 AND [sale_price] < [price])");
            });
        });
        model.Entity<ProductSize>(e =>
        {
            e.HasIndex(s => new { s.ProductId, s.Size }).IsUnique();
            e.Property(s => s.Stock).IsConcurrencyToken();
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_product_sizes_size", "[size] BETWEEN 30 AND 50");
                t.HasCheckConstraint("ck_product_sizes_stock", "[stock] >= 0");
            });
        });
        model.Entity<Order>(e =>
        {
            e.HasOne(o => o.User).WithMany().OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(o => o.Status);
            e.HasIndex(o => new { o.UserId, o.CheckoutToken }).IsUnique();
            e.Property(o => o.ReceiverPhone).IsUnicode(false);
            e.Property(o => o.Status).IsConcurrencyToken();
            e.Property(o => o.TotalAmount).HasPrecision(18, 0);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_orders_status", "[status] IN ('Pending','Shipping','Completed','Cancelled')");
                t.HasCheckConstraint("ck_orders_payment_method", "[payment_method] IN ('COD','BankTransfer')");
                t.HasCheckConstraint("ck_orders_total_amount", "[total_amount] >= 0");
            });
        });
        model.Entity<OrderDetail>(e =>
        {
            e.HasOne(d => d.Product).WithMany().OnDelete(DeleteBehavior.Restrict);
            e.Property(d => d.UnitPrice).HasPrecision(18, 0);
            e.ToTable(t => t.HasCheckConstraint("ck_order_details_quantity", "[quantity] > 0"));
        });

        // Ánh xạ tên SQL mà không đổi tên các lớp hoặc thuộc tính C#.
        foreach (var entity in model.Model.GetEntityTypes())
        {
            entity.SetTableName(JsonNamingPolicy.SnakeCaseLower.ConvertName(entity.GetTableName()!));
            foreach (var property in entity.GetProperties())
                property.SetColumnName(JsonNamingPolicy.SnakeCaseLower.ConvertName(property.Name));
        }

        foreach (var entity in model.Model.GetEntityTypes())
        {
            foreach (var key in entity.GetKeys())
                key.SetName(key.GetName()?.ToLowerInvariant());
            foreach (var foreignKey in entity.GetForeignKeys())
                foreignKey.SetConstraintName(foreignKey.GetConstraintName()?.ToLowerInvariant());
            foreach (var index in entity.GetIndexes())
                index.SetDatabaseName(index.GetDatabaseName()?.ToLowerInvariant());
        }
    }
}
