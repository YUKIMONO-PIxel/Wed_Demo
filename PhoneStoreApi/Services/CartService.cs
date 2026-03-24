using Microsoft.EntityFrameworkCore;
using PhoneStoreApi.Data;
using PhoneStoreApi.DTOs.Cart;
using PhoneStoreApi.Models;

namespace PhoneStoreApi.Services;

public class CartService : ICartService
{
    private readonly AppDbContext _db;
    public CartService(AppDbContext db) => _db = db;

    public async Task<CartDto> GetCartAsync(int userId)
    {
        var items = await _db.CartItems
            .Include(ci => ci.Product)
            .Where(ci => ci.UserId == userId)
            .Select(ci => new CartItemDto
            {
                Id = ci.Id,
                ProductId = ci.ProductId,
                ProductName = ci.Product.Name,
                UnitPrice = ci.Product.Price,
                Quantity = ci.Quantity
            })
            .ToListAsync();

        return new CartDto { Items = items };
    }

    public async Task AddToCartAsync(int userId, AddToCartDto dto)
    {
        var product = await _db.Products.FindAsync(dto.ProductId);
        if (product == null) throw new ArgumentException("Product not found.");

        var existing = await _db.CartItems
            .FirstOrDefaultAsync(ci => ci.UserId == userId && ci.ProductId == dto.ProductId);

        if (existing != null)
        {
            existing.Quantity += dto.Quantity;
        }
        else
        {
            var cartItem = new CartItem
            {
                UserId = userId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity
            };
            _db.CartItems.Add(cartItem);
        }

        await _db.SaveChangesAsync();
    }

    public async Task<bool> RemoveFromCartAsync(int userId, int cartItemId)
    {
        var item = await _db.CartItems.FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.UserId == userId);
        if (item == null) return false;
        _db.CartItems.Remove(item);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task ClearCartAsync(int userId)
    {
        var items = await _db.CartItems.Where(ci => ci.UserId == userId).ToListAsync();
        _db.CartItems.RemoveRange(items);
        await _db.SaveChangesAsync();
    }
}
