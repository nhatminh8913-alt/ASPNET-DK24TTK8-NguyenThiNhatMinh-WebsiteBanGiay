using System.Data;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanGiay.Models;
using WebsiteBanGiay.Models.Entities;
using WebsiteBanGiay.Models.ViewModels;
using WebsiteBanGiay.Services;

namespace WebsiteBanGiay.Controllers.Admin;

[Route("Admin/Product"), Authorize(Roles = Roles.Admin)]
public class AdminProductController(WebsiteBanGiayDbContext db, ProductImages images, ILogger<AdminProductController> logger) : Controller
{
    [HttpGet("")]
    [HttpGet(nameof(Index), Order = 1)]
    public async Task<IActionResult> Index(string? q, int? categoryId, int page = 1)
    {
        var products = db.Products.AsNoTracking().Include(p => p.Category).AsQueryable();
        q = q?.Trim();
        if (!string.IsNullOrEmpty(q))
            products = products.Where(p => p.ProductName.Contains(q));
        if (categoryId > 0)
            products = products.Where(p => p.CategoryId == categoryId);

        var paging = PageInfo.Create(page, await products.CountAsync(), 12);
        var rows = await products.OrderByDescending(p => p.ProductId)
            .Skip((paging.Page - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();
        return View(new AdminProductList(rows, await CategoriesAsync(), paging, q, categoryId));
    }

    [HttpGet(nameof(Create))]
    public Task<IActionResult> Create() => EditorAsync(new ProductEditor());

    [HttpPost(nameof(Create)), RequestSizeLimit(3 * 1024 * 1024)]
    public Task<IActionResult> Create(ProductEditor model) => SaveAsync(null, model);

    [HttpGet("Edit/{id:int?}")]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await db.Products.AsNoTracking().Include(p => p.Sizes).SingleOrDefaultAsync(p => p.ProductId == id);
        return product is null ? NotFound() : await EditorAsync(new ProductEditor
        {
            ProductId = id, CategoryId = product.CategoryId, ProductName = product.ProductName, Brand = product.Brand,
            Description = product.Description, Price = product.Price, SalePrice = product.SalePrice,
            ImageUrl = product.ImageUrl, IsActive = product.IsActive, EditVersion = GetEditVersion(product),
            Sizes = string.Join(Environment.NewLine, product.Sizes.OrderBy(s => s.Size).Select(s => $"{s.Size}: {s.Stock}"))
        });
    }

    [HttpPost("Edit/{id:int?}"), RequestSizeLimit(3 * 1024 * 1024)]
    public Task<IActionResult> Edit(int id, ProductEditor model) => SaveAsync(id, model);

    private async Task<IActionResult> SaveAsync(int? id, ProductEditor model)
    {
        model.ProductId = id ?? 0;
        model.ImageUrl = id.HasValue
            ? await db.Products.AsNoTracking().Where(p => p.ProductId == id).Select(p => p.ImageUrl).SingleOrDefaultAsync()
            : null;

        var sizes = ParseSizes(model.Sizes);
        if (sizes is null)
            ModelState.AddModelError(nameof(model.Sizes), "Mỗi dòng nhập size: số lượng. Size từ 30 đến 50, không trùng và tồn kho không âm.");
        if (!ModelState.IsValid)
            return await EditorAsync(model);

        string? newImage = null;
        string? previousImage = null;
        var saved = false;
        try
        {
            if (model.Image is not null)
            {
                newImage = await images.SaveAsync(model.Image);
                if (newImage is null)
                {
                    ModelState.AddModelError(nameof(model.Image), "Chọn hình JPG hoặc PNG hợp lệ, tối đa 2 MB.");
                    return await EditorAsync(model);
                }
            }

            var error = await SaveProductAsync(id, model, sizes!, newImage);
            if (error.NotFound)
                return NotFound();
            if (error.Message is not null)
            {
                if (error.Field is null)
                {
                    TempData["Error"] = error.Message;
                    return RedirectToAction(nameof(Edit), new { id });
                }

                ModelState.AddModelError(error.Field, error.Message);
                return await EditorAsync(model);
            }

            previousImage = error.PreviousImage;
            saved = true;
        }
        catch (Exception ex) when (SqlServerErrors.IsDatabaseFailure(ex) || ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(ex, "Không thể lưu sản phẩm {ProductId}.", id);
            TempData["Error"] = "Không thể lưu sản phẩm. Vui lòng thử lại.";
            return await EditorAsync(model);
        }
        finally
        {
            if (!saved)
                images.Remove(newImage);
        }

        if (newImage is not null)
            images.Remove(previousImage);
        TempData["Success"] = "Đã lưu sản phẩm.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<(bool NotFound, string? Field, string? Message, string? PreviousImage)> SaveProductAsync(
        int? id, ProductEditor model, Dictionary<int, int> sizes, string? newImage)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var product = id.HasValue
            ? await db.Products.Include(p => p.Sizes).SingleOrDefaultAsync(p => p.ProductId == id)
            : new Product();
        if (product is null)
            return (true, null, null, null);

        if (id.HasValue && model.EditVersion != GetEditVersion(product))
            return (false, null, "Sản phẩm hoặc tồn kho đã thay đổi. Vui lòng kiểm tra dữ liệu mới trước khi lưu.", null);

        if (!await db.Categories.AnyAsync(c => c.CategoryId == model.CategoryId))
            return (false, nameof(model.CategoryId), "Danh mục không tồn tại.", null);

        var removed = product.Sizes.Where(s => !sizes.ContainsKey(s.Size)).ToList();
        if (removed.Count > 0)
        {
            var removedSizes = removed.Select(s => s.Size).ToArray();
            var pending = await db.OrderDetails.AnyAsync(d => d.ProductId == id && removedSizes.Contains(d.Size) &&
                (d.Order.Status == OrderStatus.Pending || d.Order.Status == OrderStatus.Shipping));
            if (pending)
                return (false, nameof(model.Sizes), "Không thể xóa size đang có trong đơn chờ xác nhận hoặc đang giao.", null);

            db.ProductSizes.RemoveRange(removed);
        }

        var previousImage = product.ImageUrl;
        product.CategoryId = model.CategoryId;
        product.ProductName = model.ProductName.Trim();
        product.Brand = model.Brand?.Trim();
        product.Description = model.Description?.Trim();
        product.Price = model.Price!.Value;
        product.SalePrice = model.SalePrice;
        product.IsActive = model.IsActive;
        product.ImageUrl = newImage ?? previousImage;

        foreach (var (size, stock) in sizes)
        {
            var existing = product.Sizes.SingleOrDefault(s => s.Size == size);
            if (existing is null)
                product.Sizes.Add(new ProductSize { Size = size, Stock = stock });
            else
                existing.Stock = stock;
        }

        if (!id.HasValue)
            db.Products.Add(product);
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        return (false, null, null, previousImage);
    }

    [HttpPost("Delete/{id:int?}")]
    public async Task<IActionResult> Delete(int id)
    {
        string? removedImage = null;
        try
        {
            await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var product = await db.Products.FindAsync(id);
            if (product is null)
                return NotFound();

            var hasOrders = await db.OrderDetails.AnyAsync(d => d.ProductId == id);
            if (hasOrders)
                product.IsActive = false;
            else
            {
                removedImage = product.ImageUrl;
                db.Products.Remove(product);
            }

            await db.SaveChangesAsync();
            await transaction.CommitAsync();
            TempData["Success"] = hasOrders ? "Đã ẩn sản phẩm vì sản phẩm đã có trong đơn hàng." : "Đã xóa sản phẩm.";
        }
        catch (Exception ex) when (SqlServerErrors.IsDatabaseFailure(ex))
        {
            logger.LogWarning(ex, "Không thể xóa sản phẩm {ProductId}.", id);
            TempData["Error"] = "Không thể xóa sản phẩm. Vui lòng thử lại.";
            return RedirectToAction(nameof(Index));
        }

        images.Remove(removedImage);
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> EditorAsync(ProductEditor model)
    {
        model.Categories = await CategoriesAsync();
        return View("Edit", model);
    }

    private Task<List<Category>> CategoriesAsync() =>
        db.Categories.AsNoTracking().OrderBy(c => c.CategoryName).ToListAsync();

    private static string GetEditVersion(Product product)
    {
        var snapshot = new
        {
            product.ProductId, product.CategoryId, product.ProductName, product.Brand, product.Description,
            product.Price, product.SalePrice, product.ImageUrl, product.IsActive,
            Sizes = product.Sizes.OrderBy(s => s.Size).Select(s => new { s.Size, s.Stock })
        };
        return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(snapshot)));
    }

    private static Dictionary<int, int>? ParseSizes(string? text)
    {
        var sizes = new Dictionary<int, int>();
        foreach (var line in (text ?? "").Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = line.Split(':', StringSplitOptions.TrimEntries);
            if (parts.Length != 2 || !int.TryParse(parts[0], out var size) || size is < 30 or > 50 ||
                !int.TryParse(parts[1], out var stock) || stock < 0 || !sizes.TryAdd(size, stock))
                return null;
        }

        return sizes;
    }
}
