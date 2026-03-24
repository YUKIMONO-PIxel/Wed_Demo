using BCrypt.Net;
using PhoneStoreApi.Models;

namespace PhoneStoreApi.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        // Đảm bảo DB đã tạo
        context.Database.EnsureCreated();

        // 1. Seed Admin (nếu chưa tồn tại)
        if (!context.Users.Any(u => u.Username == "admin"))
        {
            var admin = new User
            {
                Username = "admin",
                Role = "Admin",
                // password: admin123
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123")
            };
            context.Users.Add(admin);
        }

        // 2. Seed một vài sản phẩm mẫu
        if (!context.Products.Any())
        {
            var products = new List<Product>
            {
                new Product { Name = "iPhone 15", Description = "Apple flagship phone", Price = 999m, ImageUrl = "https://via.placeholder.com/150" },
                new Product { Name = "Samsung Galaxy S24", Description = "Samsung flagship phone", Price = 899m, ImageUrl = "https://via.placeholder.com/150" },
                new Product { Name = "Xiaomi Mi 13", Description = "Xiaomi high‑end phone", Price = 699m, ImageUrl = "https://via.placeholder.com/150" }
            };
            context.Products.AddRange(products);
        }

        context.SaveChanges();
    }
}
