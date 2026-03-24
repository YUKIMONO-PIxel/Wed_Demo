namespace PhoneStoreApi.Services;

using PhoneStoreApi.DTOs.Cart;
using PhoneStoreApi.Models;

public interface ICartService
{
    Task<CartDto> GetCartAsync(int userId);
    Task AddToCartAsync(int userId, AddToCartDto dto);
    Task<bool> RemoveFromCartAsync(int userId, int cartItemId);
    Task ClearCartAsync(int userId);
}
