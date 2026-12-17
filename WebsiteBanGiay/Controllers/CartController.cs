using Microsoft.AspNetCore.Mvc;
using WebsiteBanGiay.Services;

namespace WebsiteBanGiay.Controllers;

public class CartController(CartService cart) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index() => View(await cart.RefreshAsync());

    [HttpPost]
    public async Task<IActionResult> Add(int productId, int size, int quantity)
    {
        var error = await cart.SetAsync(productId, size, quantity, add: true);
        Notify(error, "Đã thêm sản phẩm vào giỏ hàng.");
        return RedirectToAction("Details", "Product", new { id = productId });
    }

    [HttpPost]
    public async Task<IActionResult> Update(int productId, int size, int quantity)
    {
        var error = await cart.SetAsync(productId, size, quantity, add: false);
        Notify(error, "Đã cập nhật số lượng.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Remove(int productId, int size)
    {
        Notify(cart.Remove(productId, size) ? null : "Sản phẩm không có trong giỏ hàng.", "Đã xóa sản phẩm khỏi giỏ.");
        return RedirectToAction(nameof(Index));
    }

    private void Notify(string? error, string success) => TempData[error is null ? "Success" : "Error"] = error ?? success;
}
