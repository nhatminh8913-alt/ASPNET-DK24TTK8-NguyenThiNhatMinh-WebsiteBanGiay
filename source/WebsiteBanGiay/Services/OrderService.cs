using System.Data;
using Microsoft.EntityFrameworkCore;
using WebsiteBanGiay.Models;
using WebsiteBanGiay.Models.Entities;
using WebsiteBanGiay.Models.ViewModels;

namespace WebsiteBanGiay.Services;

public record OrderResult(int? OrderId, string? Error = null, bool AlreadyPlaced = false);

public class OrderService(WebsiteBanGiayDbContext db, ILogger<OrderService> logger)
{
    public IQueryable<Order> WithDetails => db.Orders.AsNoTracking()
        .Include(o => o.Details).ThenInclude(d => d.Product);

    public async Task<OrderResult> PlaceAsync(int userId, CheckoutModel input, Guid? currentToken, IReadOnlyList<CartItem> items)
    {
        try
        {
            return await RetryDeadlockAsync(() => PlaceOrderAsync(userId, input, currentToken, items));
        }
        catch (Exception ex) when (SqlServerErrors.IsDatabaseFailure(ex))
        {
            logger.LogWarning(ex, "Không thể tạo đơn cho khách {UserId}.", userId);
            try
            {
                var existing = await FindPlacedAsync(userId, input.CheckoutToken);
                if (existing.HasValue)
                    return new OrderResult(existing, AlreadyPlaced: true);
            }
            catch (Exception retryError) when (SqlServerErrors.IsDatabaseFailure(retryError))
            {
                logger.LogWarning(retryError, "Không thể kiểm tra lại đơn của khách {UserId}.", userId);
            }
            return new OrderResult(null, "Đặt hàng thất bại, vui lòng thử lại.");
        }
    }

    private async Task<OrderResult> PlaceOrderAsync(int userId, CheckoutModel input, Guid? currentToken, IReadOnlyList<CartItem> items)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var existing = await FindPlacedAsync(userId, input.CheckoutToken);
        if (existing.HasValue)
            return new OrderResult(existing, AlreadyPlaced: true);
        if (items.Count == 0)
            return new OrderResult(null, "Giỏ hàng đang trống.");
        if (input.CheckoutToken != currentToken)
            return new OrderResult(null, "Giỏ hàng đã thay đổi. Vui lòng kiểm tra lại trước khi đặt hàng.");

        var order = new Order
        {
            UserId = userId, ReceiverName = input.ReceiverName, ReceiverPhone = input.ReceiverPhone,
            ShippingAddress = input.ShippingAddress.Trim(), Note = input.Note?.Trim(),
            PaymentMethod = input.PaymentMethod, CheckoutToken = input.CheckoutToken
        };
        foreach (var item in items.OrderBy(i => i.ProductId).ThenBy(i => i.Size))
        {
            var variant = await db.ProductSizes.Include(s => s.Product).SingleOrDefaultAsync(s =>
                s.ProductId == item.ProductId && s.Size == item.Size && s.Product.IsActive &&
                s.Product.Category.IsActive);
            if (variant is null || variant.Stock < item.Quantity)
                return new OrderResult(null, $"{item.ProductName} size {item.Size} chỉ còn {variant?.Stock ?? 0} sản phẩm.");
            if (variant.Product.CurrentPrice != item.UnitPrice)
                return new OrderResult(null, $"Giá của {item.ProductName} vừa thay đổi. Vui lòng kiểm tra lại giỏ hàng.");

            variant.Stock -= item.Quantity;
            order.Details.Add(new OrderDetail
            {
                ProductId = item.ProductId, Size = item.Size, Quantity = item.Quantity, UnitPrice = variant.Product.CurrentPrice
            });
        }

        order.TotalAmount = order.Details.Sum(d => d.Quantity * d.UnitPrice);
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return new OrderResult(order.OrderId);
    }

    private Task<int?> FindPlacedAsync(int userId, Guid? token) => db.Orders.AsNoTracking()
        .Where(o => o.UserId == userId && o.CheckoutToken == token && o.CheckoutToken != null)
        .Select(o => (int?)o.OrderId).SingleOrDefaultAsync();

    public async Task<OrderResult> ChangeStatusAsync(int id, string next, int? customerId = null)
    {
        try
        {
            return await RetryDeadlockAsync(() => ChangeOrderStatusAsync(id, next, customerId));
        }
        catch (Exception ex) when (SqlServerErrors.IsDatabaseFailure(ex))
        {
            logger.LogWarning(ex, "Không thể cập nhật đơn {OrderId}.", id);
            return new OrderResult(id, "Không thể cập nhật đơn hàng, vui lòng thử lại.");
        }
    }

    private async Task<OrderResult> ChangeOrderStatusAsync(int id, string next, int? customerId)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var order = await db.Orders.Include(o => o.Details)
            .SingleOrDefaultAsync(o => o.OrderId == id && (customerId == null || o.UserId == customerId));
        if (order is null)
            return new OrderResult(null);

        var allowed = customerId.HasValue
            ? order.Status == OrderStatus.Pending && next == OrderStatus.Cancelled
            : OrderStatus.Next(order.Status).Contains(next);
        if (!allowed)
            return new OrderResult(id, "Không thể chuyển đơn sang trạng thái này.");

        if (next == OrderStatus.Cancelled)
        {
            foreach (var line in order.Details.OrderBy(d => d.ProductId).ThenBy(d => d.Size))
            {
                var size = await db.ProductSizes.SingleOrDefaultAsync(s => s.ProductId == line.ProductId && s.Size == line.Size);
                if (size is null || (long)size.Stock + line.Quantity > int.MaxValue)
                    return new OrderResult(id, "Không thể hoàn tồn kho. Vui lòng kiểm tra size và số lượng.");
                size.Stock += line.Quantity;
            }
        }

        order.Status = next;
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return new OrderResult(id);
    }

    private async Task<OrderResult> RetryDeadlockAsync(Func<Task<OrderResult>> operation)
    {
        const int maxRetries = 2;
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                return await operation();
            }
            catch (Exception ex) when (attempt < maxRetries && SqlServerErrors.IsDeadlock(ex))
            {
                // SQL Server rolled back the deadlocked transaction. Reload its entities on retry.
                db.ChangeTracker.Clear();
                logger.LogInformation("Thử lại giao dịch đơn hàng sau deadlock SQL Server.");
                await Task.Delay(TimeSpan.FromMilliseconds(40 * (attempt + 1)));
            }
        }
    }
}
