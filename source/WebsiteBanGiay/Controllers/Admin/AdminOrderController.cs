using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanGiay.Models;
using WebsiteBanGiay.Models.Entities;
using WebsiteBanGiay.Models.ViewModels;
using WebsiteBanGiay.Services;

namespace WebsiteBanGiay.Controllers.Admin;

[Route("Admin/Order"), Authorize(Roles = Roles.Admin)]
public class AdminOrderController(WebsiteBanGiayDbContext db, OrderService orders) : Controller
{
    [HttpGet("")]
    [HttpGet(nameof(Index), Order = 1)]
    public async Task<IActionResult> Index(string? q, string? status, int page = 1)
    {
        var query = db.Orders.AsNoTracking();
        q = q?.Trim();
        if (!string.IsNullOrEmpty(q))
        {
            var code = int.TryParse(q.TrimStart('#'), out var id) ? id : 0;
            query = query.Where(o => o.OrderId == code || o.ReceiverName.Contains(q) || o.ReceiverPhone.Contains(q));
        }
        if (status is not null && OrderStatus.All.Contains(status))
            query = query.Where(o => o.Status == status);

        var paging = PageInfo.Create(page, await query.CountAsync(), 12);
        var rows = await query.OrderByDescending(o => o.OrderDate).ThenByDescending(o => o.OrderId)
            .Skip((paging.Page - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();
        return View(new AdminOrderList(rows, paging, q, status));
    }

    [HttpGet("Details/{id:int?}")]
    public async Task<IActionResult> Details(int id)
    {
        var order = await orders.WithDetails.SingleOrDefaultAsync(o => o.OrderId == id);
        return order is null ? NotFound() : View(order);
    }

    [HttpPost("UpdateStatus/{id:int?}")]
    public async Task<IActionResult> UpdateStatus(int id, string? status)
    {
        var result = await orders.ChangeStatusAsync(id, status ?? "");
        if (result.OrderId is null)
            return NotFound();

        TempData[result.Error is null ? "Success" : "Error"] = result.Error ?? "Đã cập nhật trạng thái đơn hàng.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
