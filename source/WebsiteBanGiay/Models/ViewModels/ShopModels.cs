using System.ComponentModel.DataAnnotations;
using System.Globalization;
using WebsiteBanGiay.Models.Entities;

namespace WebsiteBanGiay.Models.ViewModels;

public static class ShopText
{
    public static string Money(decimal amount) => amount.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " ₫";
    public static string Date(DateTime utc) => utc.AddHours(7).ToString("dd/MM/yyyy HH:mm");
    public static string Payment(string method) => method == "COD" ? "Thanh toán khi nhận hàng" : "Chuyển khoản";
}

public record PageInfo(int Page, int TotalItems, int PageSize)
{
    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalItems / (double)PageSize));

    public static PageInfo Create(int page, int count, int size) =>
        new(Math.Clamp(page, 1, Math.Max(1, (int)Math.Ceiling(count / (double)size))), count, size);
}

public record HomeModel(IReadOnlyList<Category> Categories, IReadOnlyList<Product> Latest, IReadOnlyList<Product> Sale);
public record ProductListModel(IReadOnlyList<Product> Products, IReadOnlyList<Category> Categories, PageInfo Paging,
    string? Q, int? CategoryId, string? PriceRange, string? Sort);
public record ProductDetailsModel(Product Product, IReadOnlyList<Product> Related);

public record CartItem(int ProductId, string ProductName, string? ImageUrl, int Size, int Quantity, decimal UnitPrice)
{
    public decimal Total => UnitPrice * Quantity;
}

public class CheckoutModel
{
    [Display(Name = "Tên người nhận"), Required(ErrorMessage = InputRules.Required)]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên người nhận phải có từ 2 đến 100 ký tự.")]
    public string ReceiverName { get; set => field = value?.Trim() ?? ""; } = "";

    [Display(Name = "Số điện thoại"), Required(ErrorMessage = InputRules.Required)]
    [RegularExpression(InputRules.Phone, ErrorMessage = InputRules.PhoneError)]
    public string ReceiverPhone { get; set; } = "";

    [Display(Name = "Địa chỉ giao hàng"), Required(ErrorMessage = InputRules.Required), StringLength(255)]
    public string ShippingAddress { get; set; } = "";

    [Display(Name = "Ghi chú"), StringLength(500)]
    public string? Note { get; set; }

    [Display(Name = "Phương thức thanh toán"), Required(ErrorMessage = InputRules.Required)]
    [RegularExpression("^(COD|BankTransfer)$", ErrorMessage = "Phương thức thanh toán không hợp lệ.")]
    public string PaymentMethod { get; set; } = "COD";

    [Required(ErrorMessage = "Vui lòng mở lại trang đặt hàng.")]
    public Guid? CheckoutToken { get; set; }

    public IReadOnlyList<CartItem> Items { get; set; } = [];
}
