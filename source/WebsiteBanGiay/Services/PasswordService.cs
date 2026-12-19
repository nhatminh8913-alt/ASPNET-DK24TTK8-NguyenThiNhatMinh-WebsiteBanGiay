using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;
using WebsiteBanGiay.Models.Entities;

namespace WebsiteBanGiay.Services;

public static class PasswordService
{
    // BCrypt giới hạn đầu vào 72 byte. Chế độ Enhanced băm trước để giữ toàn bộ mật khẩu Unicode.
    public static string Hash(string password) => BCrypt.Net.BCrypt.EnhancedHashPassword(password);
    public static bool Verify(string password, string hash) => BCrypt.Net.BCrypt.EnhancedVerify(password, hash);
    public static string Stamp(string hash) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(hash)));

    public static int ShopUserId(this ClaimsPrincipal principal) =>
        int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    public static ClaimsPrincipal Principal(User user) => new(new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("shop:stamp", Stamp(user.PasswordHash))
        ], CookieAuthenticationDefaults.AuthenticationScheme));
}
