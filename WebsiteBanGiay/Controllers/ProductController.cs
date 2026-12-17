using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanGiay.Models;
using WebsiteBanGiay.Models.ViewModels;

namespace WebsiteBanGiay.Controllers;

public class ProductController(WebsiteBanGiayDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? q, int? categoryId, string? priceRange, string? sort, int page = 1)
    {
        var products = db.VisibleProducts.AsNoTracking();
        q = q?.Trim();
        if (!string.IsNullOrEmpty(q))
            products = products.Where(p => p.ProductName.Contains(q));
        if (categoryId > 0)
            products = products.Where(p => p.CategoryId == categoryId);

        products = priceRange switch
        {
            "under500" => products.Where(p => (p.SalePrice ?? p.Price) < 500000),
            "500to1000" => products.Where(p => (p.SalePrice ?? p.Price) >= 500000 && (p.SalePrice ?? p.Price) <= 1000000),
            "over1000" => products.Where(p => (p.SalePrice ?? p.Price) > 1000000),
            "sale" => products.Where(p => p.SalePrice != null),
            _ => products
        };
        products = sort switch
        {
            "priceAsc" => products.OrderBy(p => p.SalePrice ?? p.Price).ThenBy(p => p.ProductId),
            "priceDesc" => products.OrderByDescending(p => p.SalePrice ?? p.Price).ThenBy(p => p.ProductId),
            _ => products.OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.ProductId)
        };

        var paging = PageInfo.Create(page, await products.CountAsync(), 12);
        var items = await products.Skip((paging.Page - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();
        var categories = await db.Categories.AsNoTracking().Where(c => c.IsActive)
            .OrderBy(c => c.CategoryName).ToListAsync();
        return View(new ProductListModel(items, categories, paging, q, categoryId, priceRange, sort));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var product = await db.VisibleProducts.AsNoTracking().Include(p => p.Category)
            .Include(p => p.Sizes.Where(s => s.Stock > 0).OrderBy(s => s.Size))
            .SingleOrDefaultAsync(p => p.ProductId == id);
        if (product is null)
            return NotFound();

        var related = await db.VisibleProducts.AsNoTracking()
            .Where(p => p.CategoryId == product.CategoryId && p.ProductId != id)
            .OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.ProductId).Take(4).ToListAsync();
        return View(new ProductDetailsModel(product, related));
    }
}
