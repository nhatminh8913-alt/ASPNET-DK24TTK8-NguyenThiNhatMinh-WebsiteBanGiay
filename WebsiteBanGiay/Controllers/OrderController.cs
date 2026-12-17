using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebsiteBanGiay.Models;
using WebsiteBanGiay.Models.Entities;
using WebsiteBanGiay.Models.ViewModels;
using WebsiteBanGiay.Services;

namespace WebsiteBanGiay.Controllers;

[Authorize(Roles = Roles.Customer)]
public class OrderController(WebsiteBanGiayDbContext db, CartService cart, OrderService orders) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var items = await cart.RefreshAsync();
        if (items.Count == 0)
            return EmptyCart();

        var user = await db.Users.AsNoTracking().SingleAsync(u => u.UserId == User.ShopUserId());
        return View(new CheckoutModel
        {
            ReceiverName = user.FullName, ReceiverPhone = user.Phone, ShippingAddress = user.Address ?? "",
            CheckoutToken = cart.CheckoutToken(), Items = items
        });
    }

    [HttpPost]
    public async Task<IActionResult> Checkout(CheckoutModel model)
    {
        model.Items = cart.Read();
        if (model.CheckoutToken == Guid.Empty)
            ModelState.AddModelError("", "Vui lòng mở lại trang đặt hàng.");
        if (!ModelState.IsValid)
            return model.Items.Count == 0 ? EmptyCart() : View(model);

        var currentToken = model.Items.Count > 0 ? (Guid?)cart.CheckoutToken() : null;
        var result = await orders.PlaceAsync(User.ShopUserId(), model, currentToken, model.Items);
        if (result.Error is not null)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction("Index", "Cart");
        }

        if (currentToken == model.CheckoutToken)
            cart.Clear();
        if (!result.AlreadyPlaced)
            TempData["Success"] = "Đặt hàng thành công.";

        return RedirectToAction(nameof(Success), new { id = result.OrderId });
    }

    [HttpGet]
    public async Task<IActionResult> Success(int id)
    {
        var order = await db.Orders.AsNoTracking().SingleOrDefaultAsync(o => o.OrderId == id && o.UserId == User.ShopUserId());
        return order is null ? NotFound() : View(order);
    }

    [HttpGet]
    public async Task<IActionResult> History()
    {
        var userId = User.ShopUserId();
        return View(await db.Orders.AsNoTracking().Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate).ThenByDescending(o => o.OrderId).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var order = await orders.WithDetails.SingleOrDefaultAsync(o => o.OrderId == id && o.UserId == User.ShopUserId());
        return order is null ? NotFound() : View(order);
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await orders.ChangeStatusAsync(id, OrderStatus.Cancelled, User.ShopUserId());
        if (result.OrderId is null)
            return NotFound();

        TempData[result.Error is null ? "Success" : "Error"] = result.Error ?? "Đã hủy đơn hàng.";
        return RedirectToAction(nameof(Details), new { id });
    }

    private IActionResult EmptyCart()
    {
        TempData["Error"] = "Giỏ hàng đang trống.";
        return RedirectToAction("Index", "Cart");
    }
}
