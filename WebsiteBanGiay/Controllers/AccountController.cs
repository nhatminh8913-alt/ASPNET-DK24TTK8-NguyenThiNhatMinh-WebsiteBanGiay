using System.Security.Cryptography;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebsiteBanGiay.Models;
using WebsiteBanGiay.Models.Entities;
using WebsiteBanGiay.Models.ViewModels;
using WebsiteBanGiay.Services;

namespace WebsiteBanGiay.Controllers;

public class AccountController(WebsiteBanGiayDbContext db, IConfiguration config) : Controller
{
    private bool DemoResetEnabled => config.GetValue<bool>("Demo:EmailOnlyPasswordReset");

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost, EnableRateLimiting("account")]
    public async Task<IActionResult> Register(RegisterModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var email = Normalize(model.Email);
        if (await db.Users.AnyAsync(u => u.Email == email))
            return DuplicateEmail(model);

        db.Users.Add(new User
        {
            FullName = model.FullName, Email = email,
            Phone = model.Phone, PasswordHash = PasswordService.Hash(model.Password)
        });
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return DuplicateEmail(model);
        }

        TempData["Success"] = "Đăng ký thành công. Bạn có thể đăng nhập.";
        return RedirectToAction(nameof(Login));
    }

    private IActionResult DuplicateEmail(RegisterModel model)
    {
        ModelState.AddModelError(nameof(model.Email), "Email đã được sử dụng.");
        return View(nameof(Register), model);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl) => View(new LoginModel { ReturnUrl = returnUrl });

    [HttpPost, EnableRateLimiting("account")]
    public async Task<IActionResult> Login(LoginModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var email = Normalize(model.Email);
        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == email);
        if (user is null || !PasswordService.Verify(model.Password, user.PasswordHash))
            return AccountError("Email hoặc mật khẩu không đúng.", model);
        if (!user.IsActive)
            return AccountError("Tài khoản không hoạt động.", model);

        await HttpContext.SignInAsync(PasswordService.Principal(user));
        TempData["Success"] = "Đăng nhập thành công.";
        if (user.Role == Roles.Admin)
            return RedirectToAction("Index", "AdminDashboard");

        return Url.IsLocalUrl(model.ReturnUrl) ? LocalRedirect(model.ReturnUrl!) : RedirectToAction("Index", "Home");
    }

    [Authorize, HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        TempData["Success"] = "Đã đăng xuất.";
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult ForgotPassword() => DemoResetEnabled ? View() : NotFound();

    [HttpPost, EnableRateLimiting("account")]
    public async Task<IActionResult> ForgotPassword(EmailModel model)
    {
        if (!DemoResetEnabled)
            return NotFound();
        if (!ModelState.IsValid)
            return View(model);

        var email = Normalize(model.Email);
        var token = Guid.NewGuid().ToString("N");
        var expires = DateTime.UtcNow.AddMinutes(10);
        var updated = await db.Users.Where(u => u.Email == email && u.IsActive)
            .ExecuteUpdateAsync(setters => setters.SetProperty(u => u.ResetToken, PasswordService.Stamp(token))
                .SetProperty(u => u.ResetTokenExpiry, expires));

        return updated == 0
            ? AccountError("Email không tồn tại hoặc tài khoản không hoạt động.", model)
            : RedirectToAction(nameof(ResetPassword), new { token });
    }

    [HttpGet]
    public async Task<IActionResult> ResetPassword(string? token)
    {
        if (!DemoResetEnabled)
            return NotFound();

        SetResetHeaders();
        return await ValidReset(token).AnyAsync() ? View(new ResetPasswordModel { Token = token }) : InvalidReset();
    }

    [HttpPost, EnableRateLimiting("account")]
    public async Task<IActionResult> ResetPassword(ResetPasswordModel model)
    {
        if (!DemoResetEnabled)
            return NotFound();

        SetResetHeaders();
        if (!await ValidReset(model.Token).AnyAsync())
            return InvalidReset();
        if (!ModelState.IsValid)
            return View(model);

        var hash = PasswordService.Hash(model.Password);
        var updated = await ValidReset(model.Token).ExecuteUpdateAsync(setters => setters
            .SetProperty(u => u.PasswordHash, hash)
            .SetProperty(u => u.ResetToken, (string?)null)
            .SetProperty(u => u.ResetTokenExpiry, (DateTime?)null));

        if (updated == 0)
            return InvalidReset();

        TempData["Success"] = "Đặt lại mật khẩu thành công.";
        return RedirectToAction(nameof(Login));
    }

    private IQueryable<User> ValidReset(string? token)
    {
        var valid = Guid.TryParseExact(token, "N", out _);
        var stamp = valid ? PasswordService.Stamp(token!) : "";
        var now = DateTime.UtcNow;
        return db.Users.Where(u => valid && u.IsActive && u.ResetToken == stamp && u.ResetTokenExpiry > now);
    }

    private IActionResult InvalidReset()
    {
        TempData["Error"] = "Phiên đặt lại mật khẩu không hợp lệ hoặc đã hết hạn.";
        return RedirectToAction(nameof(ForgotPassword));
    }

    private void SetResetHeaders()
    {
        Response.Headers.CacheControl = "no-store";
        Response.Headers["Referrer-Policy"] = "no-referrer";
    }

    [Authorize, HttpGet]
    public IActionResult ChangePassword() => User.IsInRole(Roles.Admin)
        ? RedirectToAction(nameof(AdminChangePassword))
        : View();

    [Authorize, HttpPost, EnableRateLimiting("account")]
    public Task<IActionResult> ChangePassword(ChangePasswordModel model) => SavePassword(model,
        User.IsInRole(Roles.Admin) ? nameof(AdminChangePassword) : nameof(ChangePassword));

    [Authorize(Roles = Roles.Admin), HttpGet("/Admin/Account/ChangePassword")]
    public IActionResult AdminChangePassword() => View(nameof(ChangePassword));

    [Authorize(Roles = Roles.Admin), HttpPost("/Admin/Account/ChangePassword"), EnableRateLimiting("account")]
    public Task<IActionResult> AdminChangePassword(ChangePasswordModel model) =>
        SavePassword(model, nameof(AdminChangePassword));

    private async Task<IActionResult> SavePassword(ChangePasswordModel model, string redirectAction)
    {
        if (!ModelState.IsValid)
            return View(nameof(ChangePassword), model);

        var user = await db.Users.AsNoTracking().SingleAsync(u => u.UserId == User.ShopUserId());
        if (!PasswordService.Verify(model.OldPassword, user.PasswordHash))
        {
            ModelState.AddModelError(nameof(model.OldPassword), "Mật khẩu hiện tại không đúng.");
            return View(nameof(ChangePassword), model);
        }
        if (model.OldPassword == model.Password)
        {
            ModelState.AddModelError(nameof(model.Password), "Mật khẩu mới phải khác mật khẩu hiện tại.");
            return View(nameof(ChangePassword), model);
        }

        var hash = PasswordService.Hash(model.Password);
        var updated = await db.Users.Where(u => u.UserId == user.UserId && u.IsActive && u.PasswordHash == user.PasswordHash)
            .ExecuteUpdateAsync(setters => setters.SetProperty(u => u.PasswordHash, hash)
                .SetProperty(u => u.ResetToken, (string?)null)
                .SetProperty(u => u.ResetTokenExpiry, (DateTime?)null));

        if (updated == 0)
        {
            TempData["Error"] = "Tài khoản vừa thay đổi. Vui lòng đăng nhập lại.";
            return View(nameof(ChangePassword), model);
        }

        user.PasswordHash = hash;
        await HttpContext.SignInAsync(PasswordService.Principal(user));
        TempData["Success"] = "Đổi mật khẩu thành công.";
        return RedirectToAction(redirectAction);
    }

    [Authorize(Roles = Roles.Customer), HttpGet]
    public Task<IActionResult> Profile() => ShowProfile();

    [Authorize(Roles = Roles.Customer), HttpPost]
    public Task<IActionResult> Profile(ProfileModel model) => SaveProfile(model, nameof(Profile));

    [Authorize(Roles = Roles.Admin), HttpGet("/Admin/Account/Profile")]
    public Task<IActionResult> AdminProfile() => ShowProfile();

    [Authorize(Roles = Roles.Admin), HttpPost("/Admin/Account/Profile")]
    public Task<IActionResult> AdminProfile(ProfileModel model) => SaveProfile(model, nameof(AdminProfile));

    private async Task<IActionResult> ShowProfile()
    {
        var user = await db.Users.AsNoTracking().SingleAsync(u => u.UserId == User.ShopUserId());
        ViewBag.Email = user.Email;
        return View(nameof(Profile), new ProfileModel { FullName = user.FullName, Phone = user.Phone, Address = user.Address });
    }

    private async Task<IActionResult> SaveProfile(ProfileModel model, string redirectAction)
    {
        var user = await db.Users.SingleAsync(u => u.UserId == User.ShopUserId());
        ViewBag.Email = user.Email;
        if (!ModelState.IsValid)
            return View(nameof(Profile), model);

        user.FullName = model.FullName;
        user.Phone = model.Phone;
        user.Address = model.Address?.Trim();
        await db.SaveChangesAsync();
        await HttpContext.SignInAsync(PasswordService.Principal(user));
        TempData["Success"] = "Đã cập nhật thông tin cá nhân.";
        return RedirectToAction(redirectAction);
    }

    [HttpGet]
    public IActionResult Denied() => StatusCode(StatusCodes.Status403Forbidden);

    private IActionResult AccountError(string message, object model)
    {
        TempData["Error"] = message;
        return View(model);
    }

    private static string Normalize(string email) => email.Trim().ToLowerInvariant();
}
