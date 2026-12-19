using System.ComponentModel.DataAnnotations;

namespace WebsiteBanGiay.Models.Entities;

public class Category
{
    public int CategoryId { get; set; }
    [MaxLength(100)] public string CategoryName { get; set; } = "";
    [MaxLength(255)] public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

public class Product
{
    public int ProductId { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    [MaxLength(200)] public string ProductName { get; set; } = "";
    [MaxLength(100)] public string? Brand { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? SalePrice { get; set; }
    [MaxLength(255)] public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<ProductSize> Sizes { get; set; } = [];
    public decimal CurrentPrice => SalePrice ?? Price;
}

public class ProductSize
{
    public int ProductSizeId { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Size { get; set; }
    public int Stock { get; set; }
}
