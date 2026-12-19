using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebsiteBanGiay.Models;
using WebsiteBanGiay.Models.Entities;
using WebsiteBanGiay.Models.ViewModels;

namespace WebsiteBanGiay.Controllers.Admin;

[Route("Admin/Category"), Authorize(Roles = Roles.Admin)]
public class AdminCategoryController(WebsiteBanGiayDbContext db) : Controller
{
    [HttpGet("")]
    [HttpGet(nameof(Index), Order = 1)]
    public async Task<IActionResult> Index() =>
        View(await db.Categories.AsNoTracking().OrderBy(c => c.CategoryName).ToListAsync());

    [HttpGet(nameof(Create))]
    public IActionResult Create() => View("Edit", new CategoryEditor());

    [HttpPost(nameof(Create))]
    public Task<IActionResult> Create(CategoryEditor model) => SaveAsync(model, new Category());

    [HttpGet("Edit/{id:int?}")]
    public async Task<IActionResult> Edit(int id)
    {
        var category = await db.Categories.FindAsync(id);
        return category is null ? NotFound() : View(new CategoryEditor
        {
            CategoryId = id, CategoryName = category.CategoryName, Description = category.Description,
            IsActive = category.IsActive
        });
    }

    [HttpPost("Edit/{id:int?}")]
    public async Task<IActionResult> Edit(int id, CategoryEditor model)
    {
        var category = await db.Categories.FindAsync(id);
        return category is null ? NotFound() : await SaveAsync(model, category);
    }

    private async Task<IActionResult> SaveAsync(CategoryEditor model, Category category)
    {
        model.CategoryId = category.CategoryId;
        if (!ModelState.IsValid)
            return View("Edit", model);

        var name = model.CategoryName.Trim();
        if (await db.Categories.AnyAsync(c => c.CategoryName == name && c.CategoryId != category.CategoryId))
            return DuplicateName(model);

        category.CategoryName = name;
        category.Description = model.Description?.Trim();
        category.IsActive = model.IsActive;
        if (category.CategoryId == 0)
            db.Categories.Add(category);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return DuplicateName(model);
        }

        TempData["Success"] = "Đã lưu danh mục.";
        return RedirectToAction(nameof(Index));
    }

    private IActionResult DuplicateName(CategoryEditor model)
    {
        ModelState.AddModelError(nameof(model.CategoryName), "Tên danh mục đã tồn tại.");
        return View("Edit", model);
    }

    [HttpPost("Delete/{id:int?}")]
    public async Task<IActionResult> Delete(int id)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var category = await db.Categories.FindAsync(id);
        if (category is null)
            return NotFound();

        var hasProducts = await db.Products.AnyAsync(p => p.CategoryId == id);
        if (hasProducts)
            category.IsActive = false;
        else
            db.Categories.Remove(category);

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        TempData["Success"] = hasProducts ? "Đã ẩn danh mục và các sản phẩm trong danh mục." : "Đã xóa danh mục.";
        return RedirectToAction(nameof(Index));
    }
}
