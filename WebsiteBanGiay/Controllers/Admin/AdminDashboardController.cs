using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanGiay.Models;
using WebsiteBanGiay.Models.Entities;
using WebsiteBanGiay.Models.ViewModels;

namespace WebsiteBanGiay.Controllers.Admin;

[Route("Admin"), Authorize(Roles = Roles.Admin)]
public class AdminDashboardController(WebsiteBanGiayDbContext db) : Controller
{
    [HttpGet("")]
    [HttpGet("Dashboard", Order = 1)]
    [HttpGet("Dashboard/Index", Order = 1)]
    public async Task<IActionResult> Index()
    {
        var counts = await db.Orders.GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Status, x => x.Count);
        var completed = db.Orders.Where(o => o.Status == OrderStatus.Completed);
        var revenue = await completed.SumAsync(o => (decimal?)o.TotalAmount) ?? 0;

        var year = DateTime.UtcNow.AddHours(7).Year;
        var start = new DateTime(year, 1, 1).AddHours(-7);
        var end = start.AddYears(1);
        var months = await completed.Where(o => o.OrderDate >= start && o.OrderDate < end)
            .GroupBy(o => o.OrderDate.AddHours(7).Month)
            .Select(g => new SalesMonth(g.Key, g.Sum(o => o.TotalAmount))).ToDictionaryAsync(m => m.Month);

        var top = await db.OrderDetails.Where(d => d.Order.Status == OrderStatus.Completed)
            .GroupBy(d => new { d.ProductId, d.Product.ProductName })
            .Select(g => new { g.Key.ProductName, Quantity = g.Sum(d => (long)d.Quantity) })
            .OrderByDescending(p => p.Quantity).ThenBy(p => p.ProductName).Take(5)
            .Select(p => new SalesProduct(p.ProductName, p.Quantity)).ToListAsync();

        return View(new DashboardModel(counts, revenue, year, Enumerable.Range(1, 12)
            .Select(m => months.GetValueOrDefault(m) ?? new SalesMonth(m, 0)).ToList(), top));
    }
}
