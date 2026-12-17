using System.ComponentModel.DataAnnotations;

namespace WebsiteBanGiay.Models.Entities;

public class Order
{
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;
    [MaxLength(100)] public string ReceiverName { get; set; } = "";
    [MaxLength(15)] public string ReceiverPhone { get; set; } = "";
    [MaxLength(255)] public string ShippingAddress { get; set; } = "";
    [MaxLength(500)] public string? Note { get; set; }
    [MaxLength(20)] public string PaymentMethod { get; set; } = "COD";
    public decimal TotalAmount { get; set; }
    [MaxLength(20)] public string Status { get; set; } = OrderStatus.Pending;
    public Guid? CheckoutToken { get; set; }
    public List<OrderDetail> Details { get; set; } = [];
}

public class OrderDetail
{
    public int OrderDetailId { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Size { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public static class OrderStatus
{
    public const string Pending = "Pending";
    public const string Shipping = "Shipping";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";

    public static IReadOnlyList<string> All { get; } = [Pending, Shipping, Completed, Cancelled];

    public static IReadOnlyList<string> Next(string status) => status switch
    {
        Pending => [Shipping, Cancelled],
        Shipping => [Completed, Cancelled],
        _ => []
    };

    public static string Label(string status) => status switch
    {
        Pending => "Chờ xác nhận",
        Shipping => "Đang giao",
        Completed => "Hoàn thành",
        Cancelled => "Đã hủy",
        _ => status
    };
}
