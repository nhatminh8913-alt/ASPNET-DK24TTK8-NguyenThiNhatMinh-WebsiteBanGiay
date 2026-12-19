using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanGiay.Models;
using WebsiteBanGiay.Models.Entities;
using WebsiteBanGiay.Models.ViewModels;

namespace WebsiteBanGiay.Controllers.Admin;

[Route("Admin/User"), Authorize(Roles = Roles.Admin)]
public class AdminUserController(WebsiteBanGiayDbContext db) : Controller
{
    [HttpGet("")]
    [HttpGet(nameof(Index), Order = 1)]
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        var users = db.Users.AsNoTracking().Where(u => u.Role == Roles.Customer);
        q = q?.Trim();
        if (!string.IsNullOrEmpty(q))
            users = users.Where(u => u.FullName.Contains(q) || u.Email.Contains(q));

        var paging = PageInfo.Create(page, await users.CountAsync(), 12);
        var rows = await users.OrderByDescending(u => u.UserId)
            .Skip((paging.Page - 1) * paging.PageSize).Take(paging.PageSize).ToListAsync();
        return View(new AdminUserList(rows, paging, q));
    }
}
