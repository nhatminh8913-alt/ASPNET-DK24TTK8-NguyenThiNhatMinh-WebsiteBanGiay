using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanGiay.Models;
using WebsiteBanGiay.Models.ViewModels;

namespace WebsiteBanGiay.Controllers;

public class HomeController(WebsiteBanGiayDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var products = db.VisibleProducts.AsNoTracking().OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.ProductId);
        var categories = await db.Categories.AsNoTracking().Where(c => c.IsActive)
            .OrderBy(c => c.CategoryName).ToListAsync();
        return View(new HomeModel(categories, await products.Take(8).ToListAsync(),
            await products.Where(p => p.SalePrice != null).Take(4).ToListAsync()));
    }

    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Status(int code)
    {
        if (code is < 400 or > 599)
            return RedirectToAction(nameof(Index));

        Response.StatusCode = code;
        return View("Status", code);
    }

    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Error()
    {
        Response.StatusCode = 500;
        return View("Status", 500);
    }
}
