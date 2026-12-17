using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WebsiteBanGiay.Models;
using WebsiteBanGiay.Models.Entities;
using WebsiteBanGiay.Models.ViewModels;

namespace WebsiteBanGiay.Services;

public class CartService(IHttpContextAccessor accessor, WebsiteBanGiayDbContext db)
{
    private const string Key = "Cart";
    private const string CheckoutKey = "CartCheckoutToken";
    private ISession Session => accessor.HttpContext!.Session;

    public List<CartItem> Read() => Session.GetString(Key) is { } json
        ? JsonSerializer.Deserialize<List<CartItem>>(json) ?? []
        : [];

    public async Task<List<CartItem>> RefreshAsync()
    {
        var items = Read();
        if (items.Count == 0)
            return items;

        var ids = items.Select(i => i.ProductId).Distinct().ToArray();
        var products = await db.VisibleProducts.AsNoTracking().Where(p => ids.Contains(p.ProductId))
            .ToDictionaryAsync(p => p.ProductId);
        var updated = items.Select(i => products.TryGetValue(i.ProductId, out var p) ? i with
        {
            ProductName = p.ProductName, ImageUrl = p.ImageUrl, UnitPrice = p.CurrentPrice
        } : i).ToList();

        if (!updated.SequenceEqual(items))
            Save(updated);
        return updated;
    }

    public async Task<string?> SetAsync(int productId, int size, int quantity, bool add)
    {
        if (quantity < 1)
            return "Số lượng phải lớn hơn hoặc bằng 1.";

        var items = Read();
        var index = items.FindIndex(i => i.ProductId == productId && i.Size == size);
        if (!add && index < 0)
            return "Sản phẩm không có trong giỏ hàng.";

        var variant = await db.ProductSizes.AsNoTracking().Include(s => s.Product)
            .SingleOrDefaultAsync(s => s.ProductId == productId && s.Size == size &&
                s.Product.IsActive && s.Product.Category.IsActive);
        if (variant is null)
            return "Sản phẩm hoặc size này hiện không còn được bán.";

        var requested = add && index >= 0 ? (long)items[index].Quantity + quantity : quantity;
        if (requested > variant.Stock)
            return $"Chỉ còn {variant.Stock} sản phẩm size {size}.";

        var item = FromProduct(variant.Product, size, (int)requested);
        if (index >= 0)
            items[index] = item;
        else
            items.Add(item);

        Save(items);
        return null;
    }

    public bool Remove(int productId, int size)
    {
        var items = Read();
        if (items.RemoveAll(i => i.ProductId == productId && i.Size == size) == 0)
            return false;

        Save(items);
        return true;
    }

    public Guid CheckoutToken()
    {
        if (Guid.TryParse(Session.GetString(CheckoutKey), out var token))
            return token;

        token = Guid.NewGuid();
        Session.SetString(CheckoutKey, token.ToString("N"));
        return token;
    }

    public void Clear()
    {
        Session.Remove(Key);
        Session.Remove(CheckoutKey);
    }

    private void Save(List<CartItem> items)
    {
        Session.SetString(Key, JsonSerializer.Serialize(items));
        Session.SetString(CheckoutKey, Guid.NewGuid().ToString("N"));
    }

    private static CartItem FromProduct(Product product, int size, int quantity) =>
        new(product.ProductId, product.ProductName, product.ImageUrl, size, quantity, product.CurrentPrice);
}
