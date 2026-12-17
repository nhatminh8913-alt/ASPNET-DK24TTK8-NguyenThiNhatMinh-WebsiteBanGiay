using Microsoft.EntityFrameworkCore;
using WebsiteBanGiay.Models;
using WebsiteBanGiay.Models.Entities;

namespace WebsiteBanGiay.Services;

public static class DemoData
{
    public static async Task InitializeAsync(WebsiteBanGiayDbContext db, IConfiguration config)
    {
        if (config.GetValue<bool>("Demo:InitializeDatabase"))
            await db.Database.EnsureCreatedAsync();

        var email = config["Demo:AdminEmail"]?.Trim().ToLowerInvariant();
        var password = config["Demo:AdminPassword"];
        if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password) &&
            !await db.Users.AnyAsync(u => u.Email == email))
        {
            db.Users.Add(new User
            {
                Email = email, FullName = "Quản trị viên", Role = Roles.Admin,
                Phone = "0900000000", PasswordHash = PasswordService.Hash(password)
            });
        }

        if (config.GetValue<bool>("Demo:SeedCatalog") &&
            !await db.Categories.AnyAsync() && !await db.Products.AnyAsync())
        {
            var sport = new Category { CategoryName = "Giày thể thao", Description = "Chạy bộ và vận động" };
            var sneaker = new Category { CategoryName = "Giày sneaker", Description = "Phong cách hằng ngày" };
            var leather = new Category { CategoryName = "Giày da", Description = "Lịch lãm đến công sở" };
            var sandal = new Category { CategoryName = "Sandal", Description = "Thoáng nhẹ cho ngày hè" };
            db.Categories.AddRange(sport, sneaker, leather, sandal);
            db.Products.AddRange(
                Shoe(sport, "Sprint Runner", "sprint-runner", 990000, 749000),
                Shoe(sport, "Motion Knit", "motion-knit", 899000),
                Shoe(sneaker, "Street Court", "street-court", 1190000, 949000),
                Shoe(sneaker, "Metro Low", "metro-low", 799000),
                Shoe(sport, "Velocity Air", "velocity-air", 1490000, 1190000),
                Shoe(sneaker, "Studio Classic", "studio-classic", 1049000),
                Shoe(sport, "Pace Flex", "pace-flex", 749000),
                Shoe(sneaker, "Everyday Move", "everyday-move", 999000, 849000),
                Shoe(sport, "Road Trainer", "road-trainer", 1299000),
                Shoe(sneaker, "Urban Layer", "urban-layer", 1149000),
                Shoe(sport, "Active Form", "active-form", 699000),
                Shoe(sport, "Core Run", "core-run", 649000, 479000),
                Shoe(sneaker, "City Walk", "city-walk", 949000));
        }

        await db.SaveChangesAsync();
    }

    private static Product Shoe(Category category, string name, string image, decimal price, decimal? sale = null) =>
        new()
        {
            Category = category, ProductName = name, Brand = "Sneakers",
            Price = price, SalePrice = sale, ImageUrl = $"/images/products/catalog/{image}.jpg",
            Description = "Thiết kế gọn nhẹ, đế bám tốt và dễ phối đồ cho những bước đi mỗi ngày.",
            Sizes = [new() { Size = 38, Stock = 7 }, new() { Size = 39, Stock = 10 },
                new() { Size = 40, Stock = 12 }, new() { Size = 41, Stock = 8 }, new() { Size = 42, Stock = 6 }]
        };
}
