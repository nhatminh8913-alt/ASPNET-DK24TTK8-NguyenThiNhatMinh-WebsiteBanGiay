using System.ComponentModel.DataAnnotations;
using WebsiteBanGiay.Models.Entities;

namespace WebsiteBanGiay.Models.ViewModels;

public class CategoryEditor
{
    public int CategoryId { get; set; }

    [Display(Name = "Tên danh mục"), Required(ErrorMessage = InputRules.Required), StringLength(100)]
    public string CategoryName { get; set; } = "";

    [Display(Name = "Mô tả"), StringLength(255)]
    public string? Description { get; set; }

    [Display(Name = "Hiển thị ở cửa hàng")]
    public bool IsActive { get; set; } = true;
}

public class ProductEditor : IValidatableObject
{
    public int ProductId { get; set; }
    public string? EditVersion { get; set; }

    [Display(Name = "Danh mục"), Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn danh mục.")]
    public int CategoryId { get; set; }

    [Display(Name = "Tên sản phẩm"), Required(ErrorMessage = InputRules.Required), StringLength(200)]
    public string ProductName { get; set; } = "";

    [Display(Name = "Thương hiệu"), StringLength(100)]
    public string? Brand { get; set; }

    [Display(Name = "Mô tả"), StringLength(4000)]
    public string? Description { get; set; }

    [Display(Name = "Giá gốc (₫)"), Required(ErrorMessage = InputRules.Required)]
    public decimal? Price { get; set; }

    [Display(Name = "Giá khuyến mãi (₫)")]
    public decimal? SalePrice { get; set; }

    [Display(Name = "Hình sản phẩm")]
    public IFormFile? Image { get; set; }
    public string? ImageUrl { get; set; }

    [Display(Name = "Hiển thị ở cửa hàng")]
    public bool IsActive { get; set; } = true;

    [Display(Name = "Size và tồn kho"), StringLength(1000)]
    public string? Sizes { get; set; }

    public IReadOnlyList<Category> Categories { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Price is not > 0 or > 999_999_999_999_999_999 || decimal.Truncate(Price.Value) != Price.Value)
            yield return new ValidationResult("Giá gốc phải là số nguyên dương, tối đa 18 chữ số.", [nameof(Price)]);

        if (SalePrice is { } sale && (sale <= 0 || sale >= Price || decimal.Truncate(sale) != sale))
            yield return new ValidationResult("Giá khuyến mãi phải là số nguyên dương và nhỏ hơn giá gốc.", [nameof(SalePrice)]);
    }
}

public record AdminProductList(IReadOnlyList<Product> Products, IReadOnlyList<Category> Categories, PageInfo Paging,
    string? Q, int? CategoryId);
public record AdminOrderList(IReadOnlyList<Order> Orders, PageInfo Paging, string? Q, string? Status);
public record AdminUserList(IReadOnlyList<User> Users, PageInfo Paging, string? Q);
public record SalesMonth(int Month, decimal Revenue);
public record SalesProduct(string Name, long Quantity);
public record DashboardModel(IReadOnlyDictionary<string, int> Counts, decimal Revenue, int Year,
    IReadOnlyList<SalesMonth> Monthly, IReadOnlyList<SalesProduct> BestSellers);
